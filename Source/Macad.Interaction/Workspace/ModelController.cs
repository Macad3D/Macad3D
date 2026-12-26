using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Shell;
using Macad.Interaction.Dialogs;
using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Common.Serialization;
using Macad.Core.Topology;
using Macad.Presentation;

namespace Macad.Interaction;

public sealed class ModelController : BaseObject, IDisposable
{
    #region Member variables

    const int _MaxMruCount = 12;

    public ObservableCollection<string> MruList { get; }

    #endregion

    #region n'tor

    public ModelController()
    {
        MruList = InteractiveContext.Current.LoadLocalSettings<ObservableCollection<string>>("MRU")
                  ?? new ObservableCollection<string>();
        while (MruList.Count >= _MaxMruCount)
        {
            MruList.RemoveAt(MruList.Count-1);
        }

        Model.AdditionalDataSaving += _Model_AdditionalDataSaving;
    }

    //--------------------------------------------------------------------------------------------------

    ~ModelController()
    {
        Dispose(false);
    }

    //--------------------------------------------------------------------------------------------------

    public void Dispose()
    {
        Dispose(true);
    }

    //--------------------------------------------------------------------------------------------------

    void Dispose(bool disposing)
    {
        Model.AdditionalDataSaving -= _Model_AdditionalDataSaving;
        GC.SuppressFinalize(this);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Model

    public Model NewModel()
    {
        Model newModel = new();
        InteractiveContext.Current.Document = newModel;
        newModel.ResetUnsavedChanges();
        return newModel;
    }

    //--------------------------------------------------------------------------------------------------

    public Model CreateModelAs(string baseDirectory = null)
    {
        var result = InteractiveContext.Current.Dialogs.AskSaveFile(new FileDialogOptions
        {
            Title = "Create Model...",
            Filter = "Macad3D Models|*." + Model.FileExtension,
            DefaultExt = Model.FileExtension,
            InitialDirectory = baseDirectory
        });
        if (result == null)
            return null;

        var model = NewModel();
        if (model.SaveToFile(result.FileName))
        {
            return model;
        }
        else
        {
            InteractiveContext.Current.Dialogs.CannotSaveFile(result.FileName);
        }
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    public bool OpenModel(string filePath)
    {
        try
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            var context = new SerializationContext(SerializationScope.Storage);
            var model = Model.CreateFromFile(filePath, context);
            if (model == null)
            {
                switch (context.Result)
                {
                    case SerializationResult.VersionMismatch:
                        InteractiveContext.Current.Dialogs.FileVersionIsNewer(filePath);
                        break;
                    default:
                        InteractiveContext.Current.Dialogs.CannotLoadFile(filePath);
                        break;
                }

                return false;
            }

            if (context.HasErrors)
            {
                InteractiveContext.Current.Dialogs.FileLoadedWithErrors(filePath);
            }

            InteractiveContext.Current.Document = model;

            model.ResetUnsavedChanges();
            AddToMruList(filePath);

            stopwatch.Stop();
            Messages.Info(string.Format("Model " + model.Name + " loaded in {0}:{1} seconds.", stopwatch.Elapsed.Seconds, stopwatch.Elapsed.Milliseconds));
            return true;
        }
        catch (Exception e)
        {
            Messages.Exception($"Exception while loading model {filePath}.", e);
            InteractiveContext.Current.Dialogs.CannotLoadFile(filePath);
            return false;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool SaveModel()
    {
        var model = InteractiveContext.Current.Document;
        if (model.FilePath.IsNullOrEmpty())
        {
            return SaveModelAs();
        }
        else
        {
            if (model.Save())
            {
                AddToMruList(model.FilePath);
                return true;
            }
            InteractiveContext.Current.Dialogs.CannotSaveFile(model.FilePath);
        }
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool SaveModelAs()
    {
        var result = InteractiveContext.Current.Dialogs.AskSaveFile(new FileDialogOptions
        {
            Title = "Saving Model...",
            InitialDirectory = Path.GetDirectoryName(InteractiveContext.Current.Document.FilePath),
            FileName = Path.GetFileName(InteractiveContext.Current.Document.FilePath),
            Filter = "Macad3D Models|*." + Model.FileExtension,
            DefaultExt = Model.FileExtension
        });
        if (result != null)
        {
            var filePath = result.FileName;
            if (PathUtils.GetExtensionWithoutPoint(filePath).ToLower() != Model.FileExtension)
            {
                filePath += "." + Model.FileExtension;
            }
            var model = InteractiveContext.Current.Document;
            if (model.SaveToFile(filePath))
            {
                AddToMruList(model.FilePath);
                return true;
            }
            else
            {
                InteractiveContext.Current.Dialogs.CannotSaveFile(result.FileName);
            }
        }
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool OpenModelFrom(string initialDirectory)
    {
        var result = InteractiveContext.Current.Dialogs.AskOpenFile(new FileDialogOptions
        {
            Title = "Open Model...",
            Filter = "Macad3D Models|*." + Model.FileExtension,
            DefaultExt = Model.FileExtension,
            InitialDirectory = initialDirectory ?? String.Empty
        });
        if (result == null)
        {
            return false;
        }

        return OpenModel(result.FileName);
    }

    //--------------------------------------------------------------------------------------------------

    internal bool AskForSavingModelChanges()
    {
        if (InteractiveContext.Current.Document == null)
            return true;

        PresentationHelper.CommitFocusedTextBoxes();
        if (InteractiveContext.Current.Document.HasUnsavedChanges)
        {
            switch (InteractiveContext.Current.Dialogs.AskForSavingModelChanges())
            {
                case SaveChangesAnswer.Cancel:
                    return false;

                case SaveChangesAnswer.Save:
                    if (!SaveModel())
                    {
                        return false;
                    }
                    break;

                case SaveChangesAnswer.Discard:
                    break;
            }
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Generic File I/O

    public void OpenFile(string filePath, bool mergeToCurrent)
    {
        var extension = PathUtils.GetExtensionWithoutPoint(filePath);
        if (extension != null && extension.Equals(Model.FileExtension))
        {
            // Load model
            if (AskForSavingModelChanges())
            {
                OpenModel(filePath);
            }
            return;
        }

        // Try importer
        var importer = ExchangeRegistry.FindExchanger<IBodyImporter>(extension);
        if (importer == null)
            return;

        if (!mergeToCurrent)
        {
            if (!AskForSavingModelChanges())
            {
                return;
            }
        }

        // Call for Settings
        if (!ExchangerSettings.Execute<IBodyImporter>(importer))
            return;

        // Do it
        using (new ProcessingScope(null, "Importing file..."))
        {
            if (!mergeToCurrent)
            {
                NewModel();
            }

            if (importer.DoImport(filePath, out var newBodies))
            {
                foreach (var newBody in newBodies)
                {
                    CoreContext.Current?.Document?.Add(newBody);
                }

                InteractiveContext.Current.ViewportController.ZoomFitAll();
                AddToMruList(filePath);
            }

            CoreContext.Current.UndoHandler.Commit();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void AddToMruList(string filePath)
    {
        var index = MruList.IndexOfFirst(s => s.CompareIgnoreCase(filePath) == 0);
        if (index >= 0)
        {
            // Move to top of list
            MruList.Move(index, 0);
            MruList[0] = filePath;
        }
        else
        {
            if(MruList.Count >= _MaxMruCount)
                MruList.RemoveAt(MruList.Count-1);

            MruList.Insert(0, filePath);
        }

        InteractiveContext.Current.SaveLocalSettings("MRU", MruList);

        try
        {
            JumpList.AddToRecentCategory(filePath);
        }
        catch
        {
            // ignored
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void RemoveFromMruList(string filePath)
    {
        var index = MruList.IndexOfFirst(s => s.CompareIgnoreCase(filePath) == 0);
        if (index >= 0)
        {
            MruList.RemoveAt(index);
        }

        InteractiveContext.Current.SaveLocalSettings("MRU", MruList);
    }
        
    //--------------------------------------------------------------------------------------------------

    void _Model_AdditionalDataSaving(Document<InteractiveEntity> sender, FileSystem fileSystem)
    {
        if (InteractiveContext.Current?.Document != sender)
            return; // This model is not active

        var bitmap = InteractiveContext.Current?.ViewportController.RenderToBitmap(500, 500);
        if (bitmap == null)
            return;

        using (var ms = new MemoryStream())
        {
            bitmap.Save(ms, ImageFormat.Png);
            fileSystem.Write("thumbnail.png", ms.GetBuffer());
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Delete, Duplicate, Clipboard
            
    const string ClipboardContentFormat = "Macad.ModelContent.1";
        
    [SerializeType]
    class ClipboardHeader
    {
        [SerializeMember]
        public Guid ModelGuid { get; set; }

        [SerializeMember]
        public Guid[] Entities { get; set; }

        // Interaction settings of the copied entities (e.g. sketch editor viewport), keyed by settings source
        [SerializeMember]
        public Dictionary<string, string> EntitySettings { get; set; }
    }

    //--------------------------------------------------------------------------------------------------

    internal bool CanDelete(List<InteractiveEntity> entities)
    {
        return entities.Any() && entities.All(e => CoreContext.Current.Document.Contains(e));
    }

    //--------------------------------------------------------------------------------------------------
        
    /// <summary>
    /// Deletes entities from the model. If saved annotations refer to deleted bodies, the user is asked
    /// whether to delete them too, keep them (Broken), or cancel. Annotations of the Scratch set referring
    /// to deleted bodies are deleted without asking. Everything is recorded for undo, to be committed by the caller.
    /// </summary>
    internal void Delete(List<InteractiveEntity> entities)
    {
        if (!CanDelete(entities))
            return;

        // Use array copy, since the list will change
        var entitiesToDelete = entities.ToArray();
        var model = InteractiveContext.Current.Document;

        var bodies = entitiesToDelete.OfType<Body>().ToArray();
        IReadOnlyList<Annotation> referringAnnotations = [];
        if (bodies.Length > 0)
        {
            // Annotations of sets deleted along with the bodies need no question
            referringAnnotations = model.OfType<AnnotationSet>()
                                         .Except(entitiesToDelete.OfType<AnnotationSet>())
                                         .SelectMany(annotationSet => annotationSet.GetAnnotationsReferringTo(bodies))
                                         .ToList();
            if (referringAnnotations.Count > 0)
            {
                var answer = InteractiveContext.Current.Dialogs.AskDeleteReferringAnnotations(referringAnnotations.Count);
                if (answer == ReferringAnnotationsAnswer.Cancel)
                    return;
                if (answer == ReferringAnnotationsAnswer.Keep)
                {
                    referringAnnotations = [];
                }
            }

            // Not undoable, like every change to the Scratch set
            var scratch = InteractiveContext.Current.WorkspaceController?.ScratchAnnotationSet;
            if (scratch != null)
            {
                referringAnnotations = referringAnnotations.Concat(scratch.GetAnnotationsReferringTo(bodies)).ToList();
            }
        }

        InteractiveContext.Current.WorkspaceController.Selection.ChangeEntitySelection(new InteractiveEntity[0], entitiesToDelete);
        foreach (var annotation in referringAnnotations)
        {
            // An annotation referring to several bodies goes as a whole
            annotation.Set?.Remove(annotation);
        }
        model.SafeDelete(entitiesToDelete);
    }

    //--------------------------------------------------------------------------------------------------

    internal bool CanDuplicate(List<InteractiveEntity> entities)
    {
        return entities.Any() && entities.All(e => CoreContext.Current.Document.Contains(e));
    }

    //--------------------------------------------------------------------------------------------------

    internal IEnumerable<InteractiveEntity> Duplicate(List<InteractiveEntity> entities, CloneOptions cloneOptions = null)
    {
        if (!CanDuplicate(entities))
            return null;

        var context = new SerializationContext(SerializationScope.CopyPaste);
        context.SetInstance(InteractiveContext.Current.Document);
        context.SetInstance<IDocument>(InteractiveContext.Current.Document);
        var serialized = Serializer.Serialize(entities, context);

        context = new SerializationContext(SerializationScope.CopyPaste);
        context.SetInstance(InteractiveContext.Current.Document);
        context.SetInstance<IDocument>(InteractiveContext.Current.Document);
        // Recreated GUIDs also let the clones inherit the interaction settings of their originals,
        // see EntityInstanceSettingsCache.
        context.SetInstance(ReadOptions.RecreateGuids);

        cloneOptions ??= new InteractiveCloneOptions();
        cloneOptions.AddEntitiesToClone(entities);
        context.SetInstance<CloneOptions>(cloneOptions);
        var cloned = Serializer.Deserialize<InteractiveEntity[]>(serialized, context);

        if ((cloneOptions as InteractiveCloneOptions)?.IsCanceled ?? false)
            return null;

        foreach (var entity in context.GetInstanceList<InteractiveEntity>())
        {
            InteractiveContext.Current.Document.Add(entity);
            entity.RaiseVisualChanged();
        }

        InteractiveContext.Current.WorkspaceController.Selection.SelectEntities(cloned);
        return cloned;
    }

    //--------------------------------------------------------------------------------------------------

    internal bool CanCopyToClipboard(List<InteractiveEntity> entities)
    {
        return entities.Any() && entities.All(e => e is InteractiveEntity && CoreContext.Current.Document.Contains(e));
    }

    //--------------------------------------------------------------------------------------------------

    internal void CopyToClipboard(List<InteractiveEntity> entities)
    {
        if (!CanCopyToClipboard(entities))
            return;

        var context = new SerializationContext(SerializationScope.CopyPaste);
        context.SetInstance(InteractiveContext.Current.Document);
        context.SetInstance<IDocument>(InteractiveContext.Current.Document);
        // Serialize entities first to know all written instances, including nested shapes and referenced bodies
        var entitiesWriter = new Writer();
        if (!Serializer.Serialize(entitiesWriter, entities, context))
            return;

        var document = new ClipboardHeader()
        {
            ModelGuid = CoreContext.Current.Document.Guid,
            Entities = entities.Select(entity => entity.Guid).ToArray(),
            EntitySettings = EntityInstanceSettingsSnapshot.Take(entitiesWriter.WrittenInstances.OfType<Entity>())
        };
        var headerWriter = new Writer();
        if (!Serializer.Serialize(headerWriter, document, context))
            return;

        InteractiveContext.Current?.Clipboard.SetData(ClipboardContentFormat, headerWriter.ToString() + entitiesWriter.ToString());
    }

    //--------------------------------------------------------------------------------------------------

    internal bool CanPasteFromClipboard()
    {
        return InteractiveContext.Current?.Clipboard.ContainsData(ClipboardContentFormat) ?? false;
    }

    //--------------------------------------------------------------------------------------------------

    internal IEnumerable<InteractiveEntity> PasteFromClipboard(CloneOptions cloneOptions = null)
    {
        var serialized = InteractiveContext.Current?.Clipboard.GetDataAsString(ClipboardContentFormat);
        if (serialized == null)
            return null;

        var context = new SerializationContext(SerializationScope.CopyPaste);
        context.SetInstance(InteractiveContext.Current.Document);
        context.SetInstance<IDocument>(InteractiveContext.Current.Document);

        var reader = new Reader(serialized, ReadOptions.RecreateGuids);
        var header = Serializer.Deserialize<ClipboardHeader>(reader, context);
        if (header == null)
            return null;

        // Same Model -> Ask for cloning
        // Foreign Model -> Clone always
        cloneOptions ??= header.ModelGuid == CoreContext.Current.Document.Guid
                             ? new InteractiveCloneOptions()
                             : new CloneOptions(true);
        cloneOptions.AddEntitiesToClone(header.Entities);
        context.SetInstance<CloneOptions>(cloneOptions);

        // Clones get the interaction settings their originals had at copy time,
        // the originals may have changed or may not exist in this document at all.
        context.SetInstance(new EntityInstanceSettingsSnapshot(header.EntitySettings));

        var cloned = Serializer.Deserialize<InteractiveEntity[]>(reader, context);
        foreach (var entity in context.GetInstanceList<InteractiveEntity>())
        {
            InteractiveContext.Current.Document.Add(entity);
            entity.RaiseVisualChanged();
        }

        InteractiveContext.Current.WorkspaceController?.Selection?.SelectEntities(cloned);
        return cloned;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}