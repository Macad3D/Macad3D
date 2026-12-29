// Generated wrapper code for package TopLoc

#include "OcctPCH.h"
#include "TopLoc.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "gp.h"


//---------------------------------------------------------------------
//  Class  TopLoc_MapOfLocation
//---------------------------------------------------------------------

Macad::Occt::TopLoc_MapOfLocation::TopLoc_MapOfLocation()
    : Macad::Occt::BaseClass<::TopLoc_MapOfLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_MapOfLocation();
}

Macad::Occt::TopLoc_MapOfLocation::TopLoc_MapOfLocation(int theNbBuckets, Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::TopLoc_MapOfLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_MapOfLocation(theNbBuckets, Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

Macad::Occt::TopLoc_MapOfLocation::TopLoc_MapOfLocation(int theNbBuckets)
    : Macad::Occt::BaseClass<::TopLoc_MapOfLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_MapOfLocation(theNbBuckets, 0L);
}

void Macad::Occt::TopLoc_MapOfLocation::Exchange(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Exchange(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::TopLoc_MapOfLocation^ Macad::Occt::TopLoc_MapOfLocation::Assign(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    ::TopLoc_MapOfLocation* _result = new ::TopLoc_MapOfLocation();
    *_result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Assign(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_MapOfLocation(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::TopLoc_MapOfLocation::ReSize(int N)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->ReSize(N);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::TopLoc_MapOfLocation::Add(Macad::Occt::TopLoc_Location^ theKey)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Add(*(::TopLoc_Location*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_MapOfLocation::Added(Macad::Occt::TopLoc_Location^ theKey)
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = (::TopLoc_Location)((::TopLoc_MapOfLocation*)_NativeInstance)->Added(*(::TopLoc_Location*)theKey->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

bool Macad::Occt::TopLoc_MapOfLocation::Contains(Macad::Occt::TopLoc_Location^ theKey)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Contains(*(::TopLoc_Location*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

bool Macad::Occt::TopLoc_MapOfLocation::Remove(Macad::Occt::TopLoc_Location^ K)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Remove(*(::TopLoc_Location*)K->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(K);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Clear(bool doReleaseMemory)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Clear(doReleaseMemory);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_MapOfLocation::Clear()
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Clear(false);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TopLoc_MapOfLocation::Size()
{
    int _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TopLoc_MapOfLocation::IsEqual(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->IsEqual(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Union(Macad::Occt::TopLoc_MapOfLocation^ theLeft, Macad::Occt::TopLoc_MapOfLocation^ theRight)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Union(*(::TopLoc_MapOfLocation*)theLeft->NativeInstance, *(::TopLoc_MapOfLocation*)theRight->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLeft);
    System::GC::KeepAlive(theRight);
}

bool Macad::Occt::TopLoc_MapOfLocation::Unite(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Unite(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::TopLoc_MapOfLocation::HasIntersection(Macad::Occt::TopLoc_MapOfLocation^ theMap)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->HasIntersection(*(::TopLoc_MapOfLocation*)theMap->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theMap);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Intersection(Macad::Occt::TopLoc_MapOfLocation^ theLeft, Macad::Occt::TopLoc_MapOfLocation^ theRight)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Intersection(*(::TopLoc_MapOfLocation*)theLeft->NativeInstance, *(::TopLoc_MapOfLocation*)theRight->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLeft);
    System::GC::KeepAlive(theRight);
}

bool Macad::Occt::TopLoc_MapOfLocation::Intersect(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Intersect(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Subtraction(Macad::Occt::TopLoc_MapOfLocation^ theLeft, Macad::Occt::TopLoc_MapOfLocation^ theRight)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Subtraction(*(::TopLoc_MapOfLocation*)theLeft->NativeInstance, *(::TopLoc_MapOfLocation*)theRight->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLeft);
    System::GC::KeepAlive(theRight);
}

bool Macad::Occt::TopLoc_MapOfLocation::Subtract(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Subtract(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Difference(Macad::Occt::TopLoc_MapOfLocation^ theLeft, Macad::Occt::TopLoc_MapOfLocation^ theRight)
{
    ((::TopLoc_MapOfLocation*)_NativeInstance)->Difference(*(::TopLoc_MapOfLocation*)theLeft->NativeInstance, *(::TopLoc_MapOfLocation*)theRight->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLeft);
    System::GC::KeepAlive(theRight);
}

bool Macad::Occt::TopLoc_MapOfLocation::Differ(Macad::Occt::TopLoc_MapOfLocation^ theOther)
{
    bool _result = ((::TopLoc_MapOfLocation*)_NativeInstance)->Differ(*(::TopLoc_MapOfLocation*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::TopLoc_MapOfLocation::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::TopLoc_MapOfLocation::GetType();
    System::Type^ objType = obj->GetType();
    if (myType->Equals(objType) || objType->IsSubclassOf(myType))
    {
        bool _result = NativeInstance->IsEqual(*((TopLoc_MapOfLocation^)obj)->NativeInstance);
        System::GC::KeepAlive(this);
        System::GC::KeepAlive(obj);
        return _result;
    }
    return false;
}

System::Collections::Generic::IEnumerator<Macad::Occt::TopLoc_Location^>^ Macad::Occt::TopLoc_MapOfLocation::GetEnumerator()
{
    auto _iterator = gcnew Macad::Occt::TopLoc_MapOfLocation::Iterator(new ::TopLoc_MapOfLocation::Iterator(*NativeInstance));
    _iterator->SetCollection(this);
    return _iterator;
}

System::Collections::IEnumerator^ Macad::Occt::TopLoc_MapOfLocation::GetEnumerator2()
{
    auto _iterator = gcnew Macad::Occt::TopLoc_MapOfLocation::Iterator(new ::TopLoc_MapOfLocation::Iterator(*NativeInstance));
    _iterator->SetCollection(this);
    return _iterator;
}



//---------------------------------------------------------------------
//  Class  TopLoc_MapOfLocation::Iterator
//---------------------------------------------------------------------

Macad::Occt::TopLoc_MapOfLocation::Iterator::Iterator()
    : Macad::Occt::IteratorEnumerator<Macad::Occt::TopLoc_Location^, ::TopLoc_MapOfLocation::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_MapOfLocation::Iterator();
}

bool Macad::Occt::TopLoc_MapOfLocation::Iterator::More()
{
    bool _result = ((::TopLoc_MapOfLocation::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TopLoc_MapOfLocation::Iterator::Next()
{
    ((::TopLoc_MapOfLocation::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_MapOfLocation::Iterator::Value()
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = (::TopLoc_Location)((::TopLoc_MapOfLocation::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_MapOfLocation::Iterator::Key()
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = (::TopLoc_Location)((::TopLoc_MapOfLocation::Iterator*)_NativeInstance)->Key();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  TopLoc_Datum3D
//---------------------------------------------------------------------

Macad::Occt::TopLoc_Datum3D::TopLoc_Datum3D()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TopLoc_Datum3D();
}

Macad::Occt::TopLoc_Datum3D::TopLoc_Datum3D(Macad::Occt::Trsf T)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Trsf> pp_T = &T;
    NativeInstance = new ::TopLoc_Datum3D(*(gp_Trsf*)pp_T);
}

Macad::Occt::Trsf Macad::Occt::TopLoc_Datum3D::Transformation()
{
    ::gp_Trsf _nativeResult = ((::TopLoc_Datum3D*)_NativeInstance)->Transformation();
    auto _return = Macad::Occt::Trsf(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Trsf Macad::Occt::TopLoc_Datum3D::Trsf()
{
    ::gp_Trsf _nativeResult = ((::TopLoc_Datum3D*)_NativeInstance)->Trsf();
    auto _return = Macad::Occt::Trsf(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TrsfForm Macad::Occt::TopLoc_Datum3D::Form()
{
    ::gp_TrsfForm _result = ((::TopLoc_Datum3D*)_NativeInstance)->Form();
    auto _return = (Macad::Occt::TrsfForm)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TopLoc_Datum3D::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_Datum3D*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_Datum3D::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_Datum3D*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_Datum3D::ShallowDump(System::IO::TextWriter^ S)
{
    std::ostringstream oss_S;
    ((::TopLoc_Datum3D*)_NativeInstance)->ShallowDump(oss_S);
    S->Write(gcnew System::String(oss_S.str().c_str()));
    System::GC::KeepAlive(this);
}

Macad::Occt::TopLoc_Datum3D^ Macad::Occt::TopLoc_Datum3D::CreateDowncasted(::TopLoc_Datum3D* instance)
{
    return gcnew Macad::Occt::TopLoc_Datum3D( instance );
}



//---------------------------------------------------------------------
//  Class  TopLoc_SListNodeOfItemLocation
//---------------------------------------------------------------------

Macad::Occt::TopLoc_SListNodeOfItemLocation::TopLoc_SListNodeOfItemLocation(Macad::Occt::TopLoc_ItemLocation^ I, Macad::Occt::TopLoc_SListOfItemLocation^ aTail)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TopLoc_SListNodeOfItemLocation(*(::TopLoc_ItemLocation*)I->NativeInstance, *(::TopLoc_SListOfItemLocation*)aTail->NativeInstance);
    System::GC::KeepAlive(I);
    System::GC::KeepAlive(aTail);
}

Macad::Occt::TopLoc_SListOfItemLocation^ Macad::Occt::TopLoc_SListNodeOfItemLocation::Tail()
{
    ::TopLoc_SListOfItemLocation* _result = new ::TopLoc_SListOfItemLocation();
    *_result = ((::TopLoc_SListNodeOfItemLocation*)_NativeInstance)->Tail();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_SListOfItemLocation(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_ItemLocation^ Macad::Occt::TopLoc_SListNodeOfItemLocation::Value()
{
    ::TopLoc_ItemLocation& _result = ((::TopLoc_SListNodeOfItemLocation*)_NativeInstance)->Value();
    auto _return = gcnew Macad::Occt::TopLoc_ItemLocation(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_SListNodeOfItemLocation^ Macad::Occt::TopLoc_SListNodeOfItemLocation::CreateDowncasted(::TopLoc_SListNodeOfItemLocation* instance)
{
    return gcnew Macad::Occt::TopLoc_SListNodeOfItemLocation( instance );
}



//---------------------------------------------------------------------
//  Class  TopLoc_ItemLocation
//---------------------------------------------------------------------

Macad::Occt::TopLoc_ItemLocation::TopLoc_ItemLocation(Macad::Occt::TopLoc_Datum3D^ D, int P)
    : Macad::Occt::BaseClass<::TopLoc_ItemLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_ItemLocation(Handle(::TopLoc_Datum3D)(D->NativeInstance), P);
    System::GC::KeepAlive(D);
}

void Macad::Occt::TopLoc_ItemLocation::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_ItemLocation*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_ItemLocation::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_ItemLocation*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  TopLoc_SListOfItemLocation
//---------------------------------------------------------------------

Macad::Occt::TopLoc_SListOfItemLocation::TopLoc_SListOfItemLocation()
    : Macad::Occt::BaseClass<::TopLoc_SListOfItemLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_SListOfItemLocation();
}

Macad::Occt::TopLoc_SListOfItemLocation::TopLoc_SListOfItemLocation(Macad::Occt::TopLoc_ItemLocation^ anItem, Macad::Occt::TopLoc_SListOfItemLocation^ aTail)
    : Macad::Occt::BaseClass<::TopLoc_SListOfItemLocation>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_SListOfItemLocation(*(::TopLoc_ItemLocation*)anItem->NativeInstance, *(::TopLoc_SListOfItemLocation*)aTail->NativeInstance);
    System::GC::KeepAlive(anItem);
    System::GC::KeepAlive(aTail);
}

Macad::Occt::TopLoc_SListOfItemLocation^ Macad::Occt::TopLoc_SListOfItemLocation::Assign(Macad::Occt::TopLoc_SListOfItemLocation^ Other)
{
    ::TopLoc_SListOfItemLocation* _result = new ::TopLoc_SListOfItemLocation();
    *_result = ((::TopLoc_SListOfItemLocation*)_NativeInstance)->Assign(*(::TopLoc_SListOfItemLocation*)Other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_SListOfItemLocation(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _return;
}

bool Macad::Occt::TopLoc_SListOfItemLocation::IsEmpty()
{
    bool _result = ((::TopLoc_SListOfItemLocation*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TopLoc_SListOfItemLocation::Clear()
{
    ((::TopLoc_SListOfItemLocation*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopLoc_ItemLocation^ Macad::Occt::TopLoc_SListOfItemLocation::Value()
{
    const ::TopLoc_ItemLocation& _result = ((::TopLoc_SListOfItemLocation*)_NativeInstance)->Value();
    auto _return = gcnew Macad::Occt::TopLoc_ItemLocation(const_cast<::TopLoc_ItemLocation&>(_result));
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_SListOfItemLocation^ Macad::Occt::TopLoc_SListOfItemLocation::Tail()
{
    ::TopLoc_SListOfItemLocation* _result = new ::TopLoc_SListOfItemLocation();
    *_result = (::TopLoc_SListOfItemLocation)((::TopLoc_SListOfItemLocation*)_NativeInstance)->Tail();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_SListOfItemLocation(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TopLoc_SListOfItemLocation::Construct(Macad::Occt::TopLoc_ItemLocation^ anItem)
{
    ((::TopLoc_SListOfItemLocation*)_NativeInstance)->Construct(*(::TopLoc_ItemLocation*)anItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(anItem);
}

void Macad::Occt::TopLoc_SListOfItemLocation::ToTail()
{
    ((::TopLoc_SListOfItemLocation*)_NativeInstance)->ToTail();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::TopLoc_SListOfItemLocation::More()
{
    bool _result = ((::TopLoc_SListOfItemLocation*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TopLoc_SListOfItemLocation::Next()
{
    ((::TopLoc_SListOfItemLocation*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  TopLoc_Location
//---------------------------------------------------------------------

Macad::Occt::TopLoc_Location::TopLoc_Location()
    : Macad::Occt::BaseClass<::TopLoc_Location>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_Location();
}

Macad::Occt::TopLoc_Location::TopLoc_Location(Macad::Occt::Trsf T)
    : Macad::Occt::BaseClass<::TopLoc_Location>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Trsf> pp_T = &T;
    _NativeInstance = new ::TopLoc_Location(*(gp_Trsf*)pp_T);
}

Macad::Occt::TopLoc_Location::TopLoc_Location(Macad::Occt::TopLoc_Datum3D^ D)
    : Macad::Occt::BaseClass<::TopLoc_Location>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TopLoc_Location(Handle(::TopLoc_Datum3D)(D->NativeInstance));
    System::GC::KeepAlive(D);
}

bool Macad::Occt::TopLoc_Location::IsIdentity()
{
    bool _result = ((::TopLoc_Location*)_NativeInstance)->IsIdentity();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TopLoc_Location::Identity()
{
    ((::TopLoc_Location*)_NativeInstance)->Identity();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopLoc_Datum3D^ Macad::Occt::TopLoc_Location::FirstDatum()
{
    Handle(::TopLoc_Datum3D) _result = ((::TopLoc_Location*)_NativeInstance)->FirstDatum();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TopLoc_Datum3D::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::TopLoc_Location::FirstPower()
{
    int _result = ((::TopLoc_Location*)_NativeInstance)->FirstPower();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::NextLocation()
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = (::TopLoc_Location)((::TopLoc_Location*)_NativeInstance)->NextLocation();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Trsf Macad::Occt::TopLoc_Location::Transformation()
{
    ::gp_Trsf _nativeResult = ((::TopLoc_Location*)_NativeInstance)->Transformation();
    auto _return = Macad::Occt::Trsf(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::Inverted()
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = ((::TopLoc_Location*)_NativeInstance)->Inverted();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::Multiplied(Macad::Occt::TopLoc_Location^ Other)
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = ((::TopLoc_Location*)_NativeInstance)->Multiplied(*(::TopLoc_Location*)Other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::Divided(Macad::Occt::TopLoc_Location^ Other)
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = ((::TopLoc_Location*)_NativeInstance)->Divided(*(::TopLoc_Location*)Other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::Predivided(Macad::Occt::TopLoc_Location^ Other)
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = ((::TopLoc_Location*)_NativeInstance)->Predivided(*(::TopLoc_Location*)Other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _return;
}

Macad::Occt::TopLoc_Location^ Macad::Occt::TopLoc_Location::Powered(int pwr)
{
    ::TopLoc_Location* _result = new ::TopLoc_Location();
    *_result = ((::TopLoc_Location*)_NativeInstance)->Powered(pwr);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopLoc_Location(_result);
    System::GC::KeepAlive(this);
    return _return;
}

long long unsigned int Macad::Occt::TopLoc_Location::HashCode()
{
    long long unsigned int _result = ((::TopLoc_Location*)_NativeInstance)->HashCode();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TopLoc_Location::IsEqual(Macad::Occt::TopLoc_Location^ Other)
{
    bool _result = ((::TopLoc_Location*)_NativeInstance)->IsEqual(*(::TopLoc_Location*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

bool Macad::Occt::TopLoc_Location::IsDifferent(Macad::Occt::TopLoc_Location^ Other)
{
    bool _result = ((::TopLoc_Location*)_NativeInstance)->IsDifferent(*(::TopLoc_Location*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

void Macad::Occt::TopLoc_Location::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_Location*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_Location::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::TopLoc_Location*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_Location::ShallowDump(System::IO::TextWriter^ S)
{
    std::ostringstream oss_S;
    ((::TopLoc_Location*)_NativeInstance)->ShallowDump(oss_S);
    S->Write(gcnew System::String(oss_S.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TopLoc_Location::Clear()
{
    ((::TopLoc_Location*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

double Macad::Occt::TopLoc_Location::ScalePrec()
{
    double _result = ::TopLoc_Location::ScalePrec();
    return _result;
}

bool Macad::Occt::TopLoc_Location::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::TopLoc_Location::GetType();
    System::Type^ objType = obj->GetType();
    if (myType->Equals(objType) || objType->IsSubclassOf(myType))
    {
        bool _result = NativeInstance->IsEqual(*((TopLoc_Location^)obj)->NativeInstance);
        System::GC::KeepAlive(this);
        System::GC::KeepAlive(obj);
        return _result;
    }
    return false;
}


