#include "ManagedPCH.h"
#include <Interface_Static.hxx>
#include <IGESControl_Writer.hxx>
#include <IGESControl_Controller.hxx>
#include <IGESControl_Reader.hxx>

#using "Macad.Occt.dll" as_friend

using namespace System;
using namespace System::Runtime::InteropServices;

namespace Macad
{
namespace Occt
{
namespace Helper
{
	public ref class IgesWriter
	{
		IGESControl_Writer* _Writer;

		//--------------------------------------------------------------------------------------------------

	public:
		IgesWriter()
		{
			IGESControl_Controller::Init(); 
			_Writer = new IGESControl_Writer("MM", 1);
		}
		
		//--------------------------------------------------------------------------------------------------
					        
		virtual ~IgesWriter()
		{
			this->!IgesWriter();
		}

		//--------------------------------------------------------------------------------------------------

		!IgesWriter()
		{
			if(_Writer != nullptr)
			{
				delete _Writer;
				_Writer = nullptr;
			}
		}

		//--------------------------------------------------------------------------------------------------

		bool AddShape(Macad::Occt::TopoDS_Shape^ shape)
		{
			bool result = _Writer->AddShape(*shape->NativeInstance);
			System::GC::KeepAlive(this);
			System::GC::KeepAlive(shape);
			return result;
		}

		//--------------------------------------------------------------------------------------------------

		bool WriteToFile(String^ path)
		{
			char* pathCString = static_cast<char*>(Marshal::StringToCoTaskMemUTF8(path).ToPointer());
			bool result = _Writer->Write(pathCString);
			Marshal::FreeCoTaskMem((IntPtr)pathCString);
			System::GC::KeepAlive(this);
			return result;
		}
	};

	//--------------------------------------------------------------------------------------------------
	//--------------------------------------------------------------------------------------------------
			
	public ref class IgesReader
	{
		IGESControl_Reader* _Reader;

		//--------------------------------------------------------------------------------------------------

	public:
		IgesReader()
		{
			IGESControl_Controller::Init();
			Interface_Static::SetIVal ("read.iges.bspline.continuity",2);
			_Reader = new IGESControl_Reader();
		}

		//--------------------------------------------------------------------------------------------------
							        
		virtual ~IgesReader()
		{
			this->!IgesReader();
		}

		//--------------------------------------------------------------------------------------------------

		!IgesReader()
		{
			if(_Reader != nullptr)
			{
				delete _Reader;
				_Reader = nullptr;
			}
		}

		//--------------------------------------------------------------------------------------------------

		Macad::Occt::TopoDS_Shape^ GetRootShape()
		{
			if(_Reader->TransferRoots()==0)
				return nullptr;

			auto result = gcnew TopoDS_Shape(new ::TopoDS_Shape(_Reader->OneShape()));
			System::GC::KeepAlive(this);
			return result;
		}

		//--------------------------------------------------------------------------------------------------

		bool ReadFromFile(String^ path)
		{
			char* pathCString = static_cast<char*>(Marshal::StringToCoTaskMemUTF8(path).ToPointer());
			bool result = _Reader->ReadFile(pathCString) == IFSelect_RetDone;
			Marshal::FreeCoTaskMem((IntPtr)pathCString);
			System::GC::KeepAlive(this);
			return result;
		}
	};
}
}
}