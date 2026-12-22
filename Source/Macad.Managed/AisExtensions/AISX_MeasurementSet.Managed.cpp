#include "ManagedPCH.h"

#include "AISX_MeasurementSet.h"

#using "Macad.Occt.dll" as_friend
using namespace System;

namespace Macad
{
	namespace Occt
	{
		namespace Extensions
		{
			/// <summary>
			/// Draws the measurements of a measurement set on top of the model: lines, dot ends and
			/// screen-aligned value labels. Parts hidden behind the model are drawn faded and dashed.
			/// </summary>
			/// <remarks>
			/// The object draws the faded pass on its Z layer, which must be drawn after the model and before
			/// the Top layer, without depth test; Topmost is used if none is set. A child object draws the solid
			/// pass on the Top layer.
			/// Selection mode 0 has one owner for the whole set, selection mode 1 one owner per measurement.
			/// Use <see cref="GetMeasurementIndex"/> to find the measurement of a picked owner.
			/// </remarks>
			public ref class AISX_MeasurementSet sealed : public AIS_InteractiveObject
			{
			public:
				/// <summary>The kind of a line of a measurement.</summary>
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

				IMPLEMENT_TRANSIENT(AISX_MeasurementSet, AIS_InteractiveObject)

				/// <summary>Creates an empty presentation.</summary>
				AISX_MeasurementSet()
					: AIS_InteractiveObject(InitMode::Uninitialized)
				{
					NativeInstance = new ::AISX_MeasurementSet();
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Removes all measurements. The selection of each index is kept.</summary>
				void ClearMeasurements()
				{
					NativeInstance->ClearMeasurements();
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds an empty measurement.</summary>
				/// <returns>The index of the new measurement.</returns>
				int AddMeasurement()
				{
					return NativeInstance->AddMeasurement();
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a line to a measurement.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="start">The start of the line, in world coordinates.</param>
				/// <param name="end">The end of the line, in world coordinates.</param>
				/// <param name="kind">The kind of the line; extension lines are drawn thinner.</param>
				void AddSegment(int index, Pnt start, Pnt end, LineKind kind)
				{
					STRUCT_PIN(start, Pnt, gp_Pnt);
					STRUCT_PIN(end, Pnt, gp_Pnt);
					NativeInstance->AddSegment(index, *start_ptr, *end_ptr, (::AISX_MeasurementSet::LineKind)kind);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a dot end to a measurement.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="point">The centre of the dot, in world coordinates.</param>
				void AddDot(int index, Pnt point)
				{
					STRUCT_PIN(point, Pnt, gp_Pnt);
					NativeInstance->AddDot(index, *point_ptr);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Adds a polyline to a measurement, like an arc. A dash pattern runs on along it.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="points">The points of the polyline, in world coordinates. Fewer than two points are ignored.</param>
				/// <param name="kind">The kind of the line.</param>
				void AddPolyline(int index, System::Collections::Generic::IEnumerable<Pnt>^ points, LineKind kind)
				{
					std::vector<gp_Pnt> nativePoints;
					for each (Pnt point in points)
					{
						nativePoints.emplace_back(point.X, point.Y, point.Z);
					}
					NativeInstance->AddPolyline(index, nativePoints, (::AISX_MeasurementSet::LineKind)kind);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Shows the warning symbol in the label of a measurement that is not Broken, like an undefined value.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="hasWarning">Whether the warning symbol is shown.</param>
				void SetWarning(int index, bool hasWarning)
				{
					NativeInstance->SetWarning(index, hasWarning);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets a symbol shown before the value in the symbol font, like the parallel sign.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="symbol">The symbol, or null or empty for none.</param>
				void SetLabelSymbol(int index, String^ symbol)
				{
					pin_ptr<const wchar_t> symbolPtr = PtrToStringChars(symbol == nullptr ? String::Empty : symbol);
					NativeInstance->SetLabelSymbol(index, ::TCollection_ExtendedString((Standard_ExtString)symbolPtr));
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the value label of a measurement.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="anchor">The centre of the label, in world coordinates.</param>
				/// <param name="text">The text of the label.</param>
				/// <param name="isOriginalSize">Whether the value is shown in Original size; underlined dotted.</param>
				/// <param name="isOverridden">Whether the value is a manual override; underlined solid, wins over <paramref name="isOriginalSize"/>.</param>
				void SetLabel(int index, Pnt anchor, String^ text, bool isOriginalSize, bool isOverridden)
				{
					STRUCT_PIN(anchor, Pnt, gp_Pnt);
					pin_ptr<const wchar_t> textPtr = PtrToStringChars(text == nullptr ? String::Empty : text);
					NativeInstance->SetLabel(index, *anchor_ptr, ::TCollection_ExtendedString((Standard_ExtString)textPtr), isOriginalSize, isOverridden);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Marks a measurement as Broken: drawn dashed in the broken colour with a dashed label outline.</summary>
				/// <param name="index">The index of the measurement, as returned by <see cref="AddMeasurement"/>.</param>
				/// <param name="isBroken">Whether the measurement is Broken.</param>
				void SetBroken(int index, bool isBroken)
				{
					NativeInstance->SetBroken(index, isBroken);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of selected measurements.</summary>
				/// <param name="color">The colour.</param>
				void SetSelectionColor(Quantity_Color^ color)
				{
					NativeInstance->SetSelectionColor(*color->NativeInstance);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of Broken measurements.</summary>
				/// <param name="color">The colour.</param>
				void SetBrokenColor(Quantity_Color^ color)
				{
					NativeInstance->SetBrokenColor(*color->NativeInstance);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the colour of the label text.</summary>
				/// <param name="color">The colour.</param>
				void SetTextColor(Quantity_Color^ color)
				{
					NativeInstance->SetTextColor(*color->NativeInstance);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets whether the label text is italic.</summary>
				/// <param name="isItalic">Whether the text is italic.</param>
				void SetItalic(bool isItalic)
				{
					NativeInstance->SetItalic(isItalic);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Sets the factor all line widths, dot sizes and labels are scaled by.</summary>
				/// <param name="scale">The DPI scale of the viewport, 1 at 96 DPI.</param>
				void SetDpiScale(double scale)
				{
					NativeInstance->SetDpiScale(scale);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>
				/// Sets the measurement drawn selected while the whole set is selected, e.g. the one selected in a list.
				/// </summary>
				/// <param name="index">The index of the measurement, or -1 to draw all measurements selected.</param>
				void SetFocusedMeasurement(int index)
				{
					NativeInstance->SetFocusedMeasurement(index);
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>
				/// Adds the corners of the labels to a box, so that fitting the view to the box shows them completely.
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
				}

				//--------------------------------------------------------------------------------------------------

				/// <summary>Finds the measurement of a selection owner.</summary>
				/// <param name="owner">A detected or selected owner.</param>
				/// <returns>The index of the measurement, or -1 if the owner is not the owner of a single measurement.</returns>
				static int GetMeasurementIndex(SelectMgr_EntityOwner^ owner)
				{
					if (owner == nullptr)
						return -1;
					return ::AISX_MeasurementSet::GetMeasurementIndex(Handle(::SelectMgr_EntityOwner)(owner->NativeInstance));
				}
			};
		};
	}
}
