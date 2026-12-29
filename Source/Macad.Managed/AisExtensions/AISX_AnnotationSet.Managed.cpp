#include "ManagedPCH.h"

#include "AISX_AnnotationSet.h"

#using "Macad.Occt.dll" as_friend
using namespace System;

namespace Macad
{
	namespace Occt
	{
		namespace Extensions
		{
			/// <summary>
			/// Draws the annotations of an annotation set on top of the model: lines, dot ends,
			/// screen-aligned value labels, elements like a Number in its border or a Symbol, and the cross of a Point
			/// reference. Lines hidden behind the model are drawn dashed.
			/// </summary>
			/// <remarks>
			/// The object draws the hidden pass on its Z layer, which must be drawn after the model and before
			/// the Top layer, without depth test; Topmost is used if none is set. A child object draws the solid
			/// pass on the Top layer, another one the elements on the layer set with <see cref="SetElementZLayer"/>.
			/// Selection mode 0 has one owner for the whole set, selection mode 1 one owner per annotation.
			/// Use <see cref="GetAnnotationIndex"/> to find the annotation of a picked owner.
			/// </remarks>
			public ref class AISX_AnnotationSet sealed : public AIS_InteractiveObject
			{
			public:
				/// <summary>The kind of a line of an annotation.</summary>
				enum class LineKind
				{
					/// <summary>A thin line from the measured point to the dimension line.</summary>
					Extension = 0,
					/// <summary>The dimension line carrying the value.</summary>
					Dimension = 1,
					/// <summary>A line from a circle outward to the value.</summary>
					Leader = 2,
					/// <summary>A thin dashed line to a computed point, like a virtual intersection.</summary>
					Construction = 3
				};

				//--------------------------------------------------------------------------------------------------

				IMPLEMENT_TRANSIENT(AISX_AnnotationSet, AIS_InteractiveObject)

				/// <summary>Creates an empty presentation.</summary>
				AISX_AnnotationSet()
					: AIS_InteractiveObject(InitMode::Uninitialized)
				{
					NativeInstance = new ::AISX_AnnotationSet();
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Removes all annotations. The selection of each index is kept.</summary>
				void ClearAnnotations()
				{
					NativeInstance->ClearAnnotations();
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds an empty annotation.</summary>
				/// <returns>The index of the new annotation.</returns>
				int AddAnnotation()
				{
					auto _result = NativeInstance->AddAnnotation();
					System::GC::KeepAlive(this);
					return _result;
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a line to an annotation.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="start">The start of the line, in world coordinates.</param>
				/// <param name="end">The end of the line, in world coordinates.</param>
				/// <param name="kind">The kind of the line; extension lines are drawn thinner.</param>
				void AddSegment(int index, Pnt start, Pnt end, LineKind kind)
				{
					STRUCT_PIN(start, Pnt, gp_Pnt);
					STRUCT_PIN(end, Pnt, gp_Pnt);
					NativeInstance->AddSegment(index, *start_ptr, *end_ptr, (::AISX_AnnotationSet::LineKind)kind);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a dot end to an annotation.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="point">The centre of the dot, in world coordinates.</param>
				void AddDot(int index, Pnt point)
				{
					STRUCT_PIN(point, Pnt, gp_Pnt);
					NativeInstance->AddDot(index, *point_ptr);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a polyline to an annotation, like an arc. A dash pattern runs on along it.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="points">The points of the polyline, in world coordinates. Fewer than two points are ignored.</param>
				/// <param name="kind">The kind of the line.</param>
				void AddPolyline(int index, System::Collections::Generic::IEnumerable<Pnt>^ points, LineKind kind)
				{
					std::vector<gp_Pnt> nativePoints;
					for each (Pnt point in points)
					{
						nativePoints.emplace_back(point.X, point.Y, point.Z);
					}
					NativeInstance->AddPolyline(index, nativePoints, (::AISX_AnnotationSet::LineKind)kind);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Shows the warning symbol in the label of an annotation that is not Broken, like an undefined value.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="hasWarning">Whether the warning symbol is shown.</param>
				void SetWarning(int index, bool hasWarning)
				{
					NativeInstance->SetWarning(index, hasWarning);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a symbol shown before the value in the symbol font, like the parallel sign.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="symbol">The symbol, or null or empty for none.</param>
				void SetLabelSymbol(int index, String^ symbol)
				{
					pin_ptr<const wchar_t> symbolPtr = PtrToStringChars(symbol == nullptr ? String::Empty : symbol);
					NativeInstance->SetLabelSymbol(index, ::TCollection_ExtendedString((Standard_ExtString)symbolPtr));
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the value label of an annotation.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="anchor">The centre of the label, in world coordinates.</param>
				/// <param name="text">The text of the label.</param>
				/// <param name="isOriginalSize">Whether the value is shown in Original size; underlined dotted.</param>
				/// <param name="isOverridden">Whether the value is a manual override; underlined solid, wins over <paramref name="isOriginalSize"/>.</param>
				void SetLabel(int index, Pnt anchor, String^ text, bool isOriginalSize, bool isOverridden)
				{
					STRUCT_PIN(anchor, Pnt, gp_Pnt);
					pin_ptr<const wchar_t> textPtr = PtrToStringChars(text == nullptr ? String::Empty : text);
					NativeInstance->SetLabel(index, *anchor_ptr, ::TCollection_ExtendedString((Standard_ExtString)textPtr), isOriginalSize, isOverridden);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a text in a filled border, drawn at the end of a leader or on a point.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="anchor">The centre of the text, in world coordinates.</param>
				/// <param name="text">The text.</param>
				/// <param name="outline">The corners of the border around the text, in pixels at a DPI scale of 1, y up.
				/// Closed, convex and around the origin; fewer than three corners are ignored.</param>
				void SetElement(int index, Pnt anchor, String^ text, System::Collections::Generic::IEnumerable<Pnt2d>^ outline)
				{
					STRUCT_PIN(anchor, Pnt, gp_Pnt);
					pin_ptr<const wchar_t> textPtr = PtrToStringChars(text == nullptr ? String::Empty : text);
					std::vector<gp_XY> nativeOutline;
					for each (Pnt2d point in outline)
					{
						nativeOutline.emplace_back(point.X, point.Y);
					}
					NativeInstance->SetElement(index, *anchor_ptr, ::TCollection_ExtendedString((Standard_ExtString)textPtr), nativeOutline);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets strokes, like those of a Symbol, drawn at the end of a leader or on a point.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="anchor">The origin of the strokes, in world coordinates.</param>
				/// <param name="strokes">The points of each stroke, in pixels at a DPI scale of 1, y up.</param>
				/// <param name="outline">The corners around the strokes, in the same units. Closed, convex and around the
				/// origin; fewer than three corners are ignored.</param>
				/// <param name="hasBorder">Whether the outline is a border, which is filled and has dark strokes on it.
				/// Without a border, the strokes have a dark halo, the outline is not drawn, and the leader ends at the
				/// rectangle around it.</param>
				void SetElement(int index, Pnt anchor, System::Collections::Generic::IEnumerable<System::Collections::Generic::IReadOnlyList<Pnt2d>^>^ strokes,
								System::Collections::Generic::IEnumerable<Pnt2d>^ outline, bool hasBorder)
				{
					STRUCT_PIN(anchor, Pnt, gp_Pnt);
					std::vector<std::vector<gp_XY>> nativeStrokes;
					for each (System::Collections::Generic::IReadOnlyList<Pnt2d>^ stroke in strokes)
					{
						nativeStrokes.emplace_back();
						for each (Pnt2d point in stroke)
						{
							nativeStrokes.back().emplace_back(point.X, point.Y);
						}
					}
					std::vector<gp_XY> nativeOutline;
					for each (Pnt2d point in outline)
					{
						nativeOutline.emplace_back(point.X, point.Y);
					}
					NativeInstance->SetElement(index, *anchor_ptr, nativeStrokes, nativeOutline, hasBorder);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a block of text, like that of a Note, drawn at the end of a leader or on a point.</summary>
				/// <remarks>The leader ends at the middle of the side of the outline that is nearer to its point.</remarks>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="anchor">The centre of the block, in world coordinates.</param>
				/// <param name="lines">The lines of the text, from top to bottom. They are left-aligned.</param>
				/// <param name="lineHeight">The distance between two lines, in pixels at a DPI scale of 1.</param>
				/// <param name="outline">The corners of the rectangle around the text, in the same units, y up and centred on the
				/// origin; fewer than three corners are ignored.</param>
				/// <param name="hasBorder">Whether the outline is a border, which is filled and has dark text on it.
				/// Without a border, the text has a dark halo and the outline is not drawn.</param>
				void SetTextElement(int index, Pnt anchor, System::Collections::Generic::IEnumerable<String^>^ lines, double lineHeight,
									System::Collections::Generic::IEnumerable<Pnt2d>^ outline, bool hasBorder)
				{
					STRUCT_PIN(anchor, Pnt, gp_Pnt);
					std::vector<::TCollection_ExtendedString> nativeLines;
					for each (String^ line in lines)
					{
						pin_ptr<const wchar_t> linePtr = PtrToStringChars(line == nullptr ? String::Empty : line);
						nativeLines.emplace_back((Standard_ExtString)linePtr);
					}
					std::vector<gp_XY> nativeOutline;
					for each (Pnt2d point in outline)
					{
						nativeOutline.emplace_back(point.X, point.Y);
					}
					NativeInstance->SetTextElement(index, *anchor_ptr, nativeLines, lineHeight, nativeOutline, hasBorder);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a cross of two lines at a point, like a Point reference lying in a face. Its size is the
				/// same at every zoom.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="point">Where the lines cross, in world coordinates.</param>
				/// <param name="first">The direction of the first line, in world coordinates.</param>
				/// <param name="second">The direction of the second line, in world coordinates.</param>
				/// <param name="size">The length of a line seen from the front, in pixels at a DPI scale of 1.</param>
				void SetCross(int index, Pnt point, Dir first, Dir second, double size)
				{
					STRUCT_PIN(point, Pnt, gp_Pnt);
					STRUCT_PIN(first, Dir, gp_Dir);
					STRUCT_PIN(second, Dir, gp_Dir);
					NativeInstance->SetCross(index, *point_ptr, *first_ptr, *second_ptr, size);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a cross of two lines at a point that faces the viewer in every view.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="point">Where the lines cross, in world coordinates.</param>
				/// <param name="size">The length of a line, in pixels at a DPI scale of 1.</param>
				void SetCross(int index, Pnt point, double size)
				{
					STRUCT_PIN(point, Pnt, gp_Pnt);
					NativeInstance->SetCross(index, *point_ptr, size);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Measures the text of an element, for the size of its border.</summary>
				/// <param name="text">The text.</param>
				/// <returns>The width in pixels at a DPI scale of 1.</returns>
				double GetElementTextWidth(String^ text)
				{
					pin_ptr<const wchar_t> textPtr = PtrToStringChars(text == nullptr ? String::Empty : text);
					auto _result = NativeInstance->ElementTextWidth(::TCollection_ExtendedString((Standard_ExtString)textPtr));
					System::GC::KeepAlive(this);
					return _result;
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the layer the elements are drawn on. Topmost is used if none is set.</summary>
				/// <param name="layerId">An immediate layer without depth test, drawn after the Top layer.</param>
				void SetElementZLayer(int layerId)
				{
					NativeInstance->SetElementZLayer(layerId);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Marks an annotation as Broken: drawn dashed in the broken colour with a dashed label outline.</summary>
				/// <param name="index">The index of the annotation, as returned by <see cref="AddAnnotation"/>.</param>
				/// <param name="isBroken">Whether the annotation is Broken.</param>
				void SetBroken(int index, bool isBroken)
				{
					NativeInstance->SetBroken(index, isBroken);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of selected annotations.</summary>
				/// <param name="color">The colour.</param>
				void SetSelectionColor(Quantity_Color^ color)
				{
					NativeInstance->SetSelectionColor(*color->NativeInstance);
					System::GC::KeepAlive(this);
					System::GC::KeepAlive(color);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of Broken annotations.</summary>
				/// <param name="color">The colour.</param>
				void SetBrokenColor(Quantity_Color^ color)
				{
					NativeInstance->SetBrokenColor(*color->NativeInstance);
					System::GC::KeepAlive(this);
					System::GC::KeepAlive(color);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of the label text.</summary>
				/// <param name="color">The colour.</param>
				void SetTextColor(Quantity_Color^ color)
				{
					NativeInstance->SetTextColor(*color->NativeInstance);
					System::GC::KeepAlive(this);
					System::GC::KeepAlive(color);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets whether the label text is italic.</summary>
				/// <param name="isItalic">Whether the text is italic.</param>
				void SetItalic(bool isItalic)
				{
					NativeInstance->SetItalic(isItalic);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the factor all line widths, dot sizes and labels are scaled by.</summary>
				/// <param name="scale">The DPI scale of the viewport, 1 at 96 DPI.</param>
				void SetDpiScale(double scale)
				{
					NativeInstance->SetDpiScale(scale);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>
				/// Sets the annotation drawn selected while the whole set is selected, e.g. the one selected in a list.
				/// </summary>
				/// <param name="index">The index of the annotation, or -1 to draw all annotations selected.</param>
				void SetFocusedAnnotation(int index)
				{
					NativeInstance->SetFocusedAnnotation(index);
					System::GC::KeepAlive(this);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>
				/// Adds the corners of the labels and elements to a box, so that fitting the view to the box shows them completely.
				/// </summary>
				/// <remarks>
				/// The labels have a constant size in pixels, their size in world units is taken at the current scale
				/// of the view. Fitting the view changes the scale, so repeat fitting until the box converges.
				/// </remarks>
				/// <param name="box">The box to extend.</param>
				/// <param name="view">The view whose camera and window size define the size of the labels.</param>
				void AddLabelsToBox(Bnd_Box^ box, V3d_View^ view)
				{
					NativeInstance->AddLabelsToBox(*box->NativeInstance, Handle(::V3d_View)(view->NativeInstance));
					System::GC::KeepAlive(this);
					System::GC::KeepAlive(box);
					System::GC::KeepAlive(view);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Finds the annotation of a selection owner.</summary>
				/// <param name="owner">A detected or selected owner.</param>
				/// <returns>The index of the annotation, or -1 if the owner is not the owner of a single annotation.</returns>
				static int GetAnnotationIndex(SelectMgr_EntityOwner^ owner)
				{
					if (owner == nullptr)
						return -1;
					int _result = ::AISX_AnnotationSet::GetAnnotationIndex(Handle(::SelectMgr_EntityOwner)(owner->NativeInstance));
					System::GC::KeepAlive(owner);
					return _result;
				}
			};
		};
	}
}
