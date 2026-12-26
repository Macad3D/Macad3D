using System.Collections.Generic;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Interaction.Visual;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// What all tools creating annotations share: the annotation is previewed in the look of the Active set while
/// it is created, then added to this set and selected. The tool then ends, or starts over for the next one.
/// </summary>
public abstract class AnnotationToolBase : Tool
{
    #region Properties

    /// <summary>
    /// The name of the tool, shown in the hints, like "Distance".
    /// </summary>
    protected abstract string ToolName { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the tool stays active after an annotation was added, for the next one. Without, the tool
    /// ends. Either way, the added annotation is selected.
    /// </summary>
    protected virtual bool RepeatsAfterCreation
    {
        get { return false; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The set the annotations go into: the Active set when the tool was started.
    /// </summary>
    public AnnotationSet TargetSet { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The annotation being created, which is shown as preview; null if there is none.
    /// </summary>
    public Annotation CurrentAnnotation { get; private set; }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    bool _IsSelectingCreated;
    AnnotationSet _PreviewSet;
    VisualAnnotationSet _PreviewVisual;

    #endregion

    #region Tool

    protected override bool OnStart()
    {
        TargetSet = WorkspaceController.GetActiveAnnotationSet();
        if (TargetSet == null)
            return false;

        _PreviewSet = AnnotationSet.CreatePreview(TargetSet);
        _PreviewVisual = new VisualAnnotationSet(WorkspaceController, _PreviewSet, isPreview: true);
        Add(_PreviewVisual);
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void Cleanup()
    {
        _PreviewSet?.Remove();
        _PreviewSet = null;
        _PreviewVisual = null;
        CurrentAnnotation = null;
        base.Cleanup();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts with the first step again, for the next annotation.
    /// </summary>
    protected abstract void StartOver();

    //--------------------------------------------------------------------------------------------------

    public override bool OnEntitySelectionChanging(IEnumerable<InteractiveEntity> entitiesToSelect, IEnumerable<InteractiveEntity> entitiesToUnSelect)
    {
        // A running tool refuses selection changes, except selecting what it created
        return !_IsSelectingCreated && base.OnEntitySelectionChanging(entitiesToSelect, entitiesToUnSelect);
    }

    #endregion

    #region Creating

    /// <summary>
    /// Called when an annotation was added and selected, after the tool ended or started over.
    /// </summary>
    /// <param name="editor">The editor of the added annotation.</param>
    protected virtual void OnCreatedSelected(AnnotationEditor editor)
    {
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows another annotation as preview.
    /// </summary>
    /// <param name="annotation">The annotation, or null to show none.</param>
    protected void SetCurrentAnnotation(Annotation annotation)
    {
        if (CurrentAnnotation != null)
        {
            _PreviewSet?.Remove(CurrentAnnotation);
        }
        CurrentAnnotation = annotation;
        if (annotation != null)
        {
            _PreviewSet?.Add(annotation);
        }
        UpdatePreview();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Draws the preview again after the annotation changed.
    /// </summary>
    protected void UpdatePreview()
    {
        _PreviewVisual?.Update();
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the shown annotation to the target set, as one undo step unless it is the Scratch set, and
    /// selects it. Then the tool ends, or starts over for the next one, see <see cref="RepeatsAfterCreation"/>.
    /// </summary>
    protected void AddCurrentAnnotation()
    {
        var workspaceController = WorkspaceController;
        var targetSet = TargetSet;
        var annotation = CurrentAnnotation;
        SetCurrentAnnotation(null);
        if (annotation != null)
        {
            targetSet.Add(annotation);
            if (!targetSet.IsScratch)
            {
                CommitChanges();
            }
        }

        if (RepeatsAfterCreation)
        {
            StartOver();
        }
        else
        {
            Stop();
        }

        if (annotation != null)
        {
            _IsSelectingCreated = true;
            try
            {
                workspaceController.Selection.SelectEntity(targetSet);
                if (workspaceController.CurrentEditor is AnnotationSetEditor setEditor)
                {
                    setEditor.SelectAnnotation(annotation);
                    if (setEditor.AnnotationEditor != null)
                    {
                        OnCreatedSelected(setEditor.AnnotationEditor);
                    }
                }
            }
            finally
            {
                _IsSelectingCreated = false;
            }
        }
        workspaceController.Invalidate();
    }

    #endregion
}
