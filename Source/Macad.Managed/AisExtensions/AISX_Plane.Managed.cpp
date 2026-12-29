#include "ManagedPCH.h"

#include "AISX_Plane.h"

#using "Macad.Occt.dll" as_friend

namespace Macad
{
	namespace Occt
	{
		namespace Extensions
		{
			/// <summary>
			/// AIS interactive object to display a plane.
			/// </summary>
			/// <remarks>
			///	The following display modes are implemented:
			///	0: Wireframe
            ///	1: Shaded mode, with optional texture.
            ///
            ///	The shaded mode also reacts on FaceBoundaryDraw attribute of the drawer.
			/// </remarks>
			public ref class AISX_Plane sealed : public AIS_InteractiveObject
			{
			public:
				IMPLEMENT_TRANSIENT(AISX_Plane, AIS_InteractiveObject)

			    AISX_Plane()
					: AIS_InteractiveObject(InitMode::Uninitialized)
				{
					NativeInstance = new ::AISX_Plane();
				}

			public:
				void SetColor(Quantity_Color^ theColor, bool theIncludeHilight)
				{
				    NativeInstance->SetColor(*theColor->NativeInstance, theIncludeHilight);
				    System::GC::KeepAlive(this);
				    System::GC::KeepAlive(theColor);
				}

				void SetPlane(Pln plane)
				{
					STRUCT_PIN(plane, Pln, gp_Pln);
				    NativeInstance->SetPlane(*plane_ptr);
				    System::GC::KeepAlive(this);
				}

                void SetSize(double sizeX, double sizeY)
                {
                    NativeInstance->SetSize(sizeX, sizeY);
                    System::GC::KeepAlive(this);
                }

				void SetTexture(Image_PixMap^ thePixMap)
				{
					NativeInstance->SetTexture(thePixMap->NativeInstance);
					System::GC::KeepAlive(this);
					System::GC::KeepAlive(thePixMap);
				}
			};
		};
	}
}
