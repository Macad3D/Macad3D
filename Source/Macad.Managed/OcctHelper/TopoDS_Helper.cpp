#include "ManagedPCH.h"

#using "Macad.Occt.dll" as_friend

using namespace System;

namespace Macad
{
	namespace Occt
	{
		namespace Helper
		{
			public ref class TopoDSHelper
			{
			public:
				static int GetPartnerHashCode(TopoDS_Shape^ shape)
				{
					const auto hash64 = opencascade::hash(shape->NativeInstance->TShape().get());
					System::GC::KeepAlive(shape);
					return Hash64To32(hash64);
				}
				
			    //--------------------------------------------------------------------------------------------------

				static int GetSameHashCode(TopoDS_Shape^ shape)
				{
					const auto hash64 = std::hash<::TopoDS_Shape>{}(*shape->NativeInstance);
					System::GC::KeepAlive(shape);
					return Hash64To32(hash64);
				}
				
			    //--------------------------------------------------------------------------------------------------

				static int GetEqualHashCode(TopoDS_Shape^ shape)
				{
					auto hash64 = std::hash<::TopoDS_Shape>{}(*shape->NativeInstance);
					hash64 ^= static_cast<std::uint64_t>(shape->Orientation());
					System::GC::KeepAlive(shape);
					return Hash64To32(hash64);
				}
				
			    //--------------------------------------------------------------------------------------------------

			private:
				static int Hash64To32(std::uint64_t hash64)
				{
					// MurmurHash3 finalizer mix for good bit diffusion.
					hash64 ^= hash64 >> 33;
					hash64 *= 0xff51afd7ed558ccdULL;
					hash64 ^= hash64 >> 33;
					hash64 *= 0xc4ceb9fe1a85ec53ULL;
					hash64 ^= hash64 >> 33;

					const std::uint32_t hash32 = static_cast<std::uint32_t>(hash64 ^ (hash64 >> 32));
					return static_cast<int>(hash32);
				}
			};
		}
	}
}
