#pragma once

using namespace System::Collections::Generic;

namespace Macad
{
	namespace Occt
	{
		template <typename T, typename IT>
		public ref class IteratorEnumerator 
			: public Macad::Occt::BaseClass<IT>
			, IEnumerator<T>
	    {

		public:
			IteratorEnumerator(InitMode init)
				: Macad::Occt::BaseClass<IT>(init)
		    {};

            //--------------------------------------------------------------------------------------------------

			IteratorEnumerator(IT* nativeInstance, bool deleteOnFinalize)
				: Macad::Occt::BaseClass<IT>(nativeInstance, deleteOnFinalize)
	        {
				_Started = false;
			}

            //--------------------------------------------------------------------------------------------------

			// The native iterator points into the memory of the collection. The collection must
			// stay alive as long as the iterator is used, even if nobody else references it.
			void SetCollection(System::Object^ collection)
			{
				_Collection = collection;
			}

            //--------------------------------------------------------------------------------------------------

			virtual T Value() = 0;
			virtual bool More() = 0;
			virtual void Next() = 0;

            //--------------------------------------------------------------------------------------------------

			virtual bool MoveNext() = IEnumerator<T>::MoveNext
			{
				if(_Started)
				{
					Next();
				}
				_Started = true;

				return More();
			}

			//--------------------------------------------------------------------------------------------------

			virtual void Reset() = IEnumerator<T>::Reset
			{ 
				throw gcnew System::NotImplementedException(); 
			}

			//--------------------------------------------------------------------------------------------------

			property T Current
			{
				virtual T get() = IEnumerator<T>::Current::get
				{ 
					return Value();
				}
			};

			//--------------------------------------------------------------------------------------------------

			property System::Object^ Current2
			{
				virtual System::Object^ get() = System::Collections::IEnumerator::Current::get
				{ 
					return Value();
				}
			};

			//--------------------------------------------------------------------------------------------------

		private:			
			bool _Started;
			System::Object^ _Collection;
		};

	}; // Occt
}; // Macad
