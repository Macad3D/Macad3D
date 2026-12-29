// Generated wrapper code for package ShapeFix

#include "OcctPCH.h"
#include "ShapeFix.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "TopoDS.h"
#include "Bnd.h"
#include "Message.h"
#include "ShapeBuild.h"
#include "TopAbs.h"
#include "TopLoc.h"
#include "TopTools.h"
#include "ShapeAnalysis.h"
#include "ShapeConstruct.h"
#include "Geom.h"
#include "Geom2d.h"


//---------------------------------------------------------------------
//  Class  ShapeFix_SequenceOfWireSegment
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_SequenceOfWireSegment::ShapeFix_SequenceOfWireSegment()
    : Macad::Occt::BaseClass<::ShapeFix_SequenceOfWireSegment>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_SequenceOfWireSegment();
}

Macad::Occt::ShapeFix_SequenceOfWireSegment::ShapeFix_SequenceOfWireSegment(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::ShapeFix_SequenceOfWireSegment>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_SequenceOfWireSegment(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::ShapeFix_SequenceOfWireSegment::Size()
{
    int _result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_SequenceOfWireSegment::Length()
{
    int _result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_SequenceOfWireSegment::Lower()
{
    int _result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_SequenceOfWireSegment::Upper()
{
    int _result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_SequenceOfWireSegment::IsEmpty()
{
    bool _result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Reverse()
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Exchange(int I, int J)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Exchange(I, J);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Clear()
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeFix_SequenceOfWireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::Assign(Macad::Occt::ShapeFix_SequenceOfWireSegment^ theOther)
{
    ::ShapeFix_SequenceOfWireSegment* _result = new ::ShapeFix_SequenceOfWireSegment();
    *_result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Assign(*(::ShapeFix_SequenceOfWireSegment*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_SequenceOfWireSegment(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Remove(Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator^ thePosition)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Remove(*(::ShapeFix_SequenceOfWireSegment::Iterator*)thePosition->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Append(Macad::Occt::ShapeFix_WireSegment^ theItem)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Append(*(::ShapeFix_WireSegment*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Prepend(Macad::Occt::ShapeFix_WireSegment^ theItem)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Prepend(*(::ShapeFix_WireSegment*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::InsertBefore(int theIndex, Macad::Occt::ShapeFix_WireSegment^ theItem)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->InsertBefore(theIndex, *(::ShapeFix_WireSegment*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::InsertAfter(Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator^ thePosition, Macad::Occt::ShapeFix_WireSegment^ theItem)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->InsertAfter(*(::ShapeFix_SequenceOfWireSegment::Iterator*)thePosition->NativeInstance, *(::ShapeFix_WireSegment*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Split(int theIndex, Macad::Occt::ShapeFix_SequenceOfWireSegment^ theSeq)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Split(theIndex, *(::ShapeFix_SequenceOfWireSegment*)theSeq->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSeq);
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::First()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = (::ShapeFix_WireSegment)((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::ChangeFirst()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::Last()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = (::ShapeFix_WireSegment)((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::ChangeLast()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::Value(int theIndex)
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = (::ShapeFix_WireSegment)((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::ChangeValue(int theIndex)
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::SetValue(int theIndex, Macad::Occt::ShapeFix_WireSegment^ theItem)
{
    ((::ShapeFix_SequenceOfWireSegment*)_NativeInstance)->SetValue(theIndex, *(::ShapeFix_WireSegment*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

System::Collections::Generic::IEnumerator<Macad::Occt::ShapeFix_WireSegment^>^ Macad::Occt::ShapeFix_SequenceOfWireSegment::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::ShapeFix_WireSegment^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::ShapeFix_SequenceOfWireSegment::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::ShapeFix_WireSegment^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  ShapeFix_SequenceOfWireSegment::Iterator
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::Iterator()
    : Macad::Occt::BaseClass<::ShapeFix_SequenceOfWireSegment::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_SequenceOfWireSegment::Iterator();
}

bool Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::More()
{
    bool _result = ((::ShapeFix_SequenceOfWireSegment::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::Next()
{
    ((::ShapeFix_SequenceOfWireSegment::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::Value()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = (::ShapeFix_WireSegment)((::ShapeFix_SequenceOfWireSegment::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_WireSegment^ Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::ChangeValue()
{
    ::ShapeFix_WireSegment* _result = new ::ShapeFix_WireSegment();
    *_result = ((::ShapeFix_SequenceOfWireSegment::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_WireSegment(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::IsEqual(Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator^ theOther)
{
    bool _result = ((::ShapeFix_SequenceOfWireSegment::Iterator*)_NativeInstance)->IsEqual(*(::ShapeFix_SequenceOfWireSegment::Iterator*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::ShapeFix_SequenceOfWireSegment::Iterator::GetType();
    System::Type^ objType = obj->GetType();
    if (myType->Equals(objType) || objType->IsSubclassOf(myType))
    {
        bool _result = NativeInstance->IsEqual(*((Iterator^)obj)->NativeInstance);
        System::GC::KeepAlive(this);
        System::GC::KeepAlive(obj);
        return _result;
    }
    return false;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_DataMapOfShapeBox2d
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ShapeFix_DataMapOfShapeBox2d()
    : Macad::Occt::BaseClass<::ShapeFix_DataMapOfShapeBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_DataMapOfShapeBox2d();
}

Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ShapeFix_DataMapOfShapeBox2d(int theNbBuckets, Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::ShapeFix_DataMapOfShapeBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_DataMapOfShapeBox2d(theNbBuckets, Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ShapeFix_DataMapOfShapeBox2d(int theNbBuckets)
    : Macad::Occt::BaseClass<::ShapeFix_DataMapOfShapeBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_DataMapOfShapeBox2d(theNbBuckets, 0L);
}

void Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Exchange(Macad::Occt::ShapeFix_DataMapOfShapeBox2d^ theOther)
{
    ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Exchange(*(::ShapeFix_DataMapOfShapeBox2d*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::ShapeFix_DataMapOfShapeBox2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Assign(Macad::Occt::ShapeFix_DataMapOfShapeBox2d^ theOther)
{
    ::ShapeFix_DataMapOfShapeBox2d* _result = new ::ShapeFix_DataMapOfShapeBox2d();
    *_result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Assign(*(::ShapeFix_DataMapOfShapeBox2d*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeFix_DataMapOfShapeBox2d(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ReSize(int N)
{
    ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->ReSize(N);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Bind(Macad::Occt::TopoDS_Shape^ theKey, Macad::Occt::Bnd_Box2d^ theItem)
{
    bool _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Bind(*(::TopoDS_Shape*)theKey->NativeInstance, *(::Bnd_Box2d*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    System::GC::KeepAlive(theItem);
    return _result;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Bound(Macad::Occt::TopoDS_Shape^ theKey, Macad::Occt::Bnd_Box2d^ theItem)
{
    const ::Bnd_Box2d* _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Bound(*(::TopoDS_Shape*)theKey->NativeInstance, *(::Bnd_Box2d*)theItem->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(new ::Bnd_Box2d(*_result));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    System::GC::KeepAlive(theItem);
    return _return;
}

bool Macad::Occt::ShapeFix_DataMapOfShapeBox2d::IsBound(Macad::Occt::TopoDS_Shape^ theKey)
{
    bool _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->IsBound(*(::TopoDS_Shape*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

bool Macad::Occt::ShapeFix_DataMapOfShapeBox2d::UnBind(Macad::Occt::TopoDS_Shape^ theKey)
{
    bool _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->UnBind(*(::TopoDS_Shape*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Seek(Macad::Occt::TopoDS_Shape^ theKey)
{
    const ::Bnd_Box2d* _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Seek(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(new ::Bnd_Box2d(*_result));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Find(Macad::Occt::TopoDS_Shape^ theKey)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Find(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ChangeSeek(Macad::Occt::TopoDS_Shape^ theKey)
{
    const ::Bnd_Box2d* _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->ChangeSeek(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(new ::Bnd_Box2d(*_result));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::ChangeFind(Macad::Occt::TopoDS_Shape^ theKey)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->ChangeFind(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

void Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Clear(bool doReleaseMemory)
{
    ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Clear(doReleaseMemory);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Clear()
{
    ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Clear(false);
    System::GC::KeepAlive(this);
}

int Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Size()
{
    int _result = ((::ShapeFix_DataMapOfShapeBox2d*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_DataMapOfShapeBox2d::Iterator
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::Iterator()
    : Macad::Occt::BaseClass<::ShapeFix_DataMapOfShapeBox2d::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_DataMapOfShapeBox2d::Iterator();
}

bool Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::More()
{
    bool _result = ((::ShapeFix_DataMapOfShapeBox2d::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::Next()
{
    ((::ShapeFix_DataMapOfShapeBox2d::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::Value()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::ShapeFix_DataMapOfShapeBox2d::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::ChangeValue()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::ShapeFix_DataMapOfShapeBox2d::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_DataMapOfShapeBox2d::Iterator::Key()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::ShapeFix_DataMapOfShapeBox2d::Iterator*)_NativeInstance)->Key();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  ShapeFix
//---------------------------------------------------------------------

Macad::Occt::ShapeFix::ShapeFix()
    : Macad::Occt::BaseClass<::ShapeFix>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix();
}

bool Macad::Occt::ShapeFix::SameParameter(Macad::Occt::TopoDS_Shape^ shape, bool enforce, double preci, Macad::Occt::Message_ProgressRange^ theProgress)
{
    bool _result = ::ShapeFix::SameParameter(*(::TopoDS_Shape*)shape->NativeInstance, enforce, preci, *(::Message_ProgressRange*)theProgress->NativeInstance, nullptr);
    System::GC::KeepAlive(shape);
    System::GC::KeepAlive(theProgress);
    return _result;
}

bool Macad::Occt::ShapeFix::SameParameter(Macad::Occt::TopoDS_Shape^ shape, bool enforce, double preci)
{
    bool _result = ::ShapeFix::SameParameter(*(::TopoDS_Shape*)shape->NativeInstance, enforce, preci, ::Message_ProgressRange(), nullptr);
    System::GC::KeepAlive(shape);
    return _result;
}

bool Macad::Occt::ShapeFix::SameParameter(Macad::Occt::TopoDS_Shape^ shape, bool enforce)
{
    bool _result = ::ShapeFix::SameParameter(*(::TopoDS_Shape*)shape->NativeInstance, enforce, 0., ::Message_ProgressRange(), nullptr);
    System::GC::KeepAlive(shape);
    return _result;
}

void Macad::Occt::ShapeFix::EncodeRegularity(Macad::Occt::TopoDS_Shape^ shape, double tolang)
{
    ::ShapeFix::EncodeRegularity(*(::TopoDS_Shape*)shape->NativeInstance, tolang);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::ShapeFix::EncodeRegularity(Macad::Occt::TopoDS_Shape^ shape)
{
    ::ShapeFix::EncodeRegularity(*(::TopoDS_Shape*)shape->NativeInstance, 1.0E-10);
    System::GC::KeepAlive(shape);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix::RemoveSmallEdges(Macad::Occt::TopoDS_Shape^ shape, double Tolerance, Macad::Occt::ShapeBuild_ReShape^ context)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    Handle(::ShapeBuild_ReShape) h_context = context->NativeInstance;
    *_result = ::ShapeFix::RemoveSmallEdges(*(::TopoDS_Shape*)shape->NativeInstance, Tolerance, h_context);
    context->NativeInstance = h_context.get();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(shape);
    System::GC::KeepAlive(context);
    return _return;
}

bool Macad::Occt::ShapeFix::FixVertexPosition(Macad::Occt::TopoDS_Shape^ theshape, double theTolerance, Macad::Occt::ShapeBuild_ReShape^ thecontext)
{
    bool _result = ::ShapeFix::FixVertexPosition(*(::TopoDS_Shape*)theshape->NativeInstance, theTolerance, Handle(::ShapeBuild_ReShape)(thecontext->NativeInstance));
    System::GC::KeepAlive(theshape);
    System::GC::KeepAlive(thecontext);
    return _result;
}

double Macad::Occt::ShapeFix::LeastEdgeSize(Macad::Occt::TopoDS_Shape^ theshape)
{
    double _result = ::ShapeFix::LeastEdgeSize(*(::TopoDS_Shape*)theshape->NativeInstance);
    System::GC::KeepAlive(theshape);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Root
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Root::ShapeFix_Root()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Root();
}

void Macad::Occt::ShapeFix_Root::Set(Macad::Occt::ShapeFix_Root^ Root)
{
    ((::ShapeFix_Root*)_NativeInstance)->Set(Handle(::ShapeFix_Root)(Root->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Root);
}

void Macad::Occt::ShapeFix_Root::SetContext(Macad::Occt::ShapeBuild_ReShape^ context)
{
    ((::ShapeFix_Root*)_NativeInstance)->SetContext(Handle(::ShapeBuild_ReShape)(context->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(context);
}

Macad::Occt::ShapeBuild_ReShape^ Macad::Occt::ShapeFix_Root::Context()
{
    Handle(::ShapeBuild_ReShape) _result = ((::ShapeFix_Root*)_NativeInstance)->Context();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeBuild_ReShape::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Root::SetPrecision(double preci)
{
    ((::ShapeFix_Root*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeFix_Root::Precision()
{
    double _result = ((::ShapeFix_Root*)_NativeInstance)->Precision();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_Root::SetMinTolerance(double mintol)
{
    ((::ShapeFix_Root*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeFix_Root::MinTolerance()
{
    double _result = ((::ShapeFix_Root*)_NativeInstance)->MinTolerance();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_Root::SetMaxTolerance(double maxtol)
{
    ((::ShapeFix_Root*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeFix_Root::MaxTolerance()
{
    double _result = ((::ShapeFix_Root*)_NativeInstance)->MaxTolerance();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::ShapeFix_Root::LimitTolerance(double toler)
{
    double _result = ((::ShapeFix_Root*)_NativeInstance)->LimitTolerance(toler);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeFix_Root^ Macad::Occt::ShapeFix_Root::CreateDowncasted(::ShapeFix_Root* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_ComposeShell)))
        return Macad::Occt::ShapeFix_ComposeShell::CreateDowncasted((::ShapeFix_ComposeShell*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Wire)))
        return Macad::Occt::ShapeFix_Wire::CreateDowncasted((::ShapeFix_Wire*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Face)))
        return Macad::Occt::ShapeFix_Face::CreateDowncasted((::ShapeFix_Face*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_FixSmallFace)))
        return Macad::Occt::ShapeFix_FixSmallFace::CreateDowncasted((::ShapeFix_FixSmallFace*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_FixSmallSolid)))
        return Macad::Occt::ShapeFix_FixSmallSolid::CreateDowncasted((::ShapeFix_FixSmallSolid*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Solid)))
        return Macad::Occt::ShapeFix_Solid::CreateDowncasted((::ShapeFix_Solid*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Shell)))
        return Macad::Occt::ShapeFix_Shell::CreateDowncasted((::ShapeFix_Shell*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Shape)))
        return Macad::Occt::ShapeFix_Shape::CreateDowncasted((::ShapeFix_Shape*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_SplitCommonVertex)))
        return Macad::Occt::ShapeFix_SplitCommonVertex::CreateDowncasted((::ShapeFix_SplitCommonVertex*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeFix_Wireframe)))
        return Macad::Occt::ShapeFix_Wireframe::CreateDowncasted((::ShapeFix_Wireframe*)instance);
    
    return gcnew Macad::Occt::ShapeFix_Root( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_WireSegment
//---------------------------------------------------------------------

void Macad::Occt::ShapeFix_WireSegment::Clear()
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::Orientation(Macad::Occt::TopAbs_Orientation ori)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->Orientation((::TopAbs_Orientation)ori);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopAbs_Orientation Macad::Occt::ShapeFix_WireSegment::Orientation()
{
    ::TopAbs_Orientation _result = ((::ShapeFix_WireSegment*)_NativeInstance)->Orientation();
    auto _return = (Macad::Occt::TopAbs_Orientation)_result;
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Vertex^ Macad::Occt::ShapeFix_WireSegment::FirstVertex()
{
    ::TopoDS_Vertex* _result = new ::TopoDS_Vertex();
    *_result = ((::ShapeFix_WireSegment*)_NativeInstance)->FirstVertex();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Vertex(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Vertex^ Macad::Occt::ShapeFix_WireSegment::LastVertex()
{
    ::TopoDS_Vertex* _result = new ::TopoDS_Vertex();
    *_result = ((::ShapeFix_WireSegment*)_NativeInstance)->LastVertex();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Vertex(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_WireSegment::IsClosed()
{
    bool _result = ((::ShapeFix_WireSegment*)_NativeInstance)->IsClosed();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_WireSegment::NbEdges()
{
    int _result = ((::ShapeFix_WireSegment*)_NativeInstance)->NbEdges();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Edge^ Macad::Occt::ShapeFix_WireSegment::Edge(int i)
{
    ::TopoDS_Edge* _result = new ::TopoDS_Edge();
    *_result = ((::ShapeFix_WireSegment*)_NativeInstance)->Edge(i);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Edge(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_WireSegment::SetEdge(int i, Macad::Occt::TopoDS_Edge^ edge)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->SetEdge(i, *(::TopoDS_Edge*)edge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
}

void Macad::Occt::ShapeFix_WireSegment::AddEdge(int i, Macad::Occt::TopoDS_Edge^ edge)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->AddEdge(i, *(::TopoDS_Edge*)edge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
}

void Macad::Occt::ShapeFix_WireSegment::AddEdge(int i, Macad::Occt::TopoDS_Edge^ edge, int iumin, int iumax, int ivmin, int ivmax)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->AddEdge(i, *(::TopoDS_Edge*)edge->NativeInstance, iumin, iumax, ivmin, ivmax);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
}

void Macad::Occt::ShapeFix_WireSegment::SetPatchIndex(int i, int iumin, int iumax, int ivmin, int ivmax)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->SetPatchIndex(i, iumin, iumax, ivmin, ivmax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::DefineIUMin(int i, int iumin)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->DefineIUMin(i, iumin);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::DefineIUMax(int i, int iumax)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->DefineIUMax(i, iumax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::DefineIVMin(int i, int ivmin)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->DefineIVMin(i, ivmin);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::DefineIVMax(int i, int ivmax)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->DefineIVMax(i, ivmax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_WireSegment::GetPatchIndex(int i, int% iumin, int% iumax, int% ivmin, int% ivmax)
{
    pin_ptr<int> pp_iumin = &iumin;
    pin_ptr<int> pp_iumax = &iumax;
    pin_ptr<int> pp_ivmin = &ivmin;
    pin_ptr<int> pp_ivmax = &ivmax;
    ((::ShapeFix_WireSegment*)_NativeInstance)->GetPatchIndex(i, *(int*)pp_iumin, *(int*)pp_iumax, *(int*)pp_ivmin, *(int*)pp_ivmax);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeFix_WireSegment::CheckPatchIndex(int i)
{
    bool _result = ((::ShapeFix_WireSegment*)_NativeInstance)->CheckPatchIndex(i);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_WireSegment::SetVertex(Macad::Occt::TopoDS_Vertex^ theVertex)
{
    ((::ShapeFix_WireSegment*)_NativeInstance)->SetVertex(*(::TopoDS_Vertex*)theVertex->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theVertex);
}

Macad::Occt::TopoDS_Vertex^ Macad::Occt::ShapeFix_WireSegment::GetVertex()
{
    ::TopoDS_Vertex* _result = new ::TopoDS_Vertex();
    *_result = ((::ShapeFix_WireSegment*)_NativeInstance)->GetVertex();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Vertex(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_WireSegment::IsVertex()
{
    bool _result = ((::ShapeFix_WireSegment*)_NativeInstance)->IsVertex();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_ComposeShell
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_ComposeShell::ShapeFix_ComposeShell()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_ComposeShell();
}

bool Macad::Occt::ShapeFix_ComposeShell::Perform()
{
    bool _result = ((::ShapeFix_ComposeShell*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeFix_ComposeShell::SplitEdges()
{
    ((::ShapeFix_ComposeShell*)_NativeInstance)->SplitEdges();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_ComposeShell::Result()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::ShapeFix_ComposeShell*)_NativeInstance)->Result();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_ComposeShell::DispatchWires(Macad::Occt::TopTools_SequenceOfShape^ faces, Macad::Occt::ShapeFix_SequenceOfWireSegment^ wires)
{
    ((::ShapeFix_ComposeShell*)_NativeInstance)->DispatchWires(*(::TopTools_SequenceOfShape*)faces->NativeInstance, *(::ShapeFix_SequenceOfWireSegment*)wires->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(faces);
    System::GC::KeepAlive(wires);
}

void Macad::Occt::ShapeFix_ComposeShell::SetTransferParamTool(Macad::Occt::ShapeAnalysis_TransferParameters^ TransferParam)
{
    ((::ShapeFix_ComposeShell*)_NativeInstance)->SetTransferParamTool(Handle(::ShapeAnalysis_TransferParameters)(TransferParam->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(TransferParam);
}

Macad::Occt::ShapeAnalysis_TransferParameters^ Macad::Occt::ShapeFix_ComposeShell::GetTransferParamTool()
{
    Handle(::ShapeAnalysis_TransferParameters) _result = ((::ShapeFix_ComposeShell*)_NativeInstance)->GetTransferParamTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeAnalysis_TransferParameters::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_ComposeShell^ Macad::Occt::ShapeFix_ComposeShell::CreateDowncasted(::ShapeFix_ComposeShell* instance)
{
    return gcnew Macad::Occt::ShapeFix_ComposeShell( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Edge
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Edge::ShapeFix_Edge()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Edge();
}

Macad::Occt::ShapeConstruct_ProjectCurveOnSurface^ Macad::Occt::ShapeFix_Edge::Projector()
{
    Handle(::ShapeConstruct_ProjectCurveOnSurface) _result = ((::ShapeFix_Edge*)_NativeInstance)->Projector();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeConstruct_ProjectCurveOnSurface::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_Edge::FixRemovePCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixRemovePCurve(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixRemovePCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixRemovePCurve(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixRemoveCurve3d(Macad::Occt::TopoDS_Edge^ edge)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixRemoveCurve3d(*(::TopoDS_Edge*)edge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face, bool isSeam, double prec)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, isSeam, prec);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face, bool isSeam)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, isSeam, 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location, bool isSeam, double prec)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance, isSeam, prec);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location, bool isSeam)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance, isSeam, 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face, bool isSeam, Macad::Occt::ShapeAnalysis_Surface^ surfana, double prec)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, isSeam, Handle(::ShapeAnalysis_Surface)(surfana->NativeInstance), prec);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(surfana);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face, bool isSeam, Macad::Occt::ShapeAnalysis_Surface^ surfana)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, isSeam, Handle(::ShapeAnalysis_Surface)(surfana->NativeInstance), 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(surfana);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location, bool isSeam, Macad::Occt::ShapeAnalysis_Surface^ surfana, double prec)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance, isSeam, Handle(::ShapeAnalysis_Surface)(surfana->NativeInstance), prec);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    System::GC::KeepAlive(surfana);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddPCurve(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location, bool isSeam, Macad::Occt::ShapeAnalysis_Surface^ surfana)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddPCurve(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance, isSeam, Handle(::ShapeAnalysis_Surface)(surfana->NativeInstance), 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    System::GC::KeepAlive(surfana);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixAddCurve3d(Macad::Occt::TopoDS_Edge^ edge)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixAddCurve3d(*(::TopoDS_Edge*)edge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixVertexTolerance(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixVertexTolerance(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixVertexTolerance(Macad::Occt::TopoDS_Edge^ edge)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixVertexTolerance(*(::TopoDS_Edge*)edge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixReversed2d(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixReversed2d(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixReversed2d(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::Geom_Surface^ surface, Macad::Occt::TopLoc_Location^ location)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixReversed2d(*(::TopoDS_Edge*)edge->NativeInstance, Handle(::Geom_Surface)(surface->NativeInstance), *(::TopLoc_Location*)location->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(surface);
    System::GC::KeepAlive(location);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixSameParameter(Macad::Occt::TopoDS_Edge^ edge, double tolerance)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixSameParameter(*(::TopoDS_Edge*)edge->NativeInstance, tolerance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixSameParameter(Macad::Occt::TopoDS_Edge^ edge)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixSameParameter(*(::TopoDS_Edge*)edge->NativeInstance, 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixSameParameter(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face, double tolerance)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixSameParameter(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, tolerance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_Edge::FixSameParameter(Macad::Occt::TopoDS_Edge^ edge, Macad::Occt::TopoDS_Face^ face)
{
    bool _result = ((::ShapeFix_Edge*)_NativeInstance)->FixSameParameter(*(::TopoDS_Edge*)edge->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

void Macad::Occt::ShapeFix_Edge::SetContext(Macad::Occt::ShapeBuild_ReShape^ context)
{
    ((::ShapeFix_Edge*)_NativeInstance)->SetContext(Handle(::ShapeBuild_ReShape)(context->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(context);
}

Macad::Occt::ShapeBuild_ReShape^ Macad::Occt::ShapeFix_Edge::Context()
{
    Handle(::ShapeBuild_ReShape) _result = ((::ShapeFix_Edge*)_NativeInstance)->Context();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeBuild_ReShape::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Edge^ Macad::Occt::ShapeFix_Edge::CreateDowncasted(::ShapeFix_Edge* instance)
{
    return gcnew Macad::Occt::ShapeFix_Edge( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_EdgeConnect
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_EdgeConnect::ShapeFix_EdgeConnect()
    : Macad::Occt::BaseClass<::ShapeFix_EdgeConnect>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_EdgeConnect();
}

void Macad::Occt::ShapeFix_EdgeConnect::Add(Macad::Occt::TopoDS_Edge^ aFirst, Macad::Occt::TopoDS_Edge^ aSecond)
{
    ((::ShapeFix_EdgeConnect*)_NativeInstance)->Add(*(::TopoDS_Edge*)aFirst->NativeInstance, *(::TopoDS_Edge*)aSecond->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aFirst);
    System::GC::KeepAlive(aSecond);
}

void Macad::Occt::ShapeFix_EdgeConnect::Add(Macad::Occt::TopoDS_Shape^ aShape)
{
    ((::ShapeFix_EdgeConnect*)_NativeInstance)->Add(*(::TopoDS_Shape*)aShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeFix_EdgeConnect::Build()
{
    ((::ShapeFix_EdgeConnect*)_NativeInstance)->Build();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_EdgeConnect::Clear()
{
    ((::ShapeFix_EdgeConnect*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeFix_EdgeProjAux
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_EdgeProjAux::ShapeFix_EdgeProjAux()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_EdgeProjAux();
}

Macad::Occt::ShapeFix_EdgeProjAux::ShapeFix_EdgeProjAux(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopoDS_Edge^ E)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_EdgeProjAux(*(::TopoDS_Face*)F->NativeInstance, *(::TopoDS_Edge*)E->NativeInstance);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(E);
}

void Macad::Occt::ShapeFix_EdgeProjAux::Init(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopoDS_Edge^ E)
{
    ((::ShapeFix_EdgeProjAux*)_NativeInstance)->Init(*(::TopoDS_Face*)F->NativeInstance, *(::TopoDS_Edge*)E->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(E);
}

void Macad::Occt::ShapeFix_EdgeProjAux::Compute(double preci)
{
    ((::ShapeFix_EdgeProjAux*)_NativeInstance)->Compute(preci);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeFix_EdgeProjAux::IsFirstDone()
{
    bool _result = ((::ShapeFix_EdgeProjAux*)_NativeInstance)->IsFirstDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_EdgeProjAux::IsLastDone()
{
    bool _result = ((::ShapeFix_EdgeProjAux*)_NativeInstance)->IsLastDone();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::ShapeFix_EdgeProjAux::FirstParam()
{
    double _result = ((::ShapeFix_EdgeProjAux*)_NativeInstance)->FirstParam();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::ShapeFix_EdgeProjAux::LastParam()
{
    double _result = ((::ShapeFix_EdgeProjAux*)_NativeInstance)->LastParam();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_EdgeProjAux::IsIso(Macad::Occt::Geom2d_Curve^ C)
{
    bool _result = ((::ShapeFix_EdgeProjAux*)_NativeInstance)->IsIso(Handle(::Geom2d_Curve)(C->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
    return _result;
}

Macad::Occt::ShapeFix_EdgeProjAux^ Macad::Occt::ShapeFix_EdgeProjAux::CreateDowncasted(::ShapeFix_EdgeProjAux* instance)
{
    return gcnew Macad::Occt::ShapeFix_EdgeProjAux( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Wire
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Wire::ShapeFix_Wire()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Wire();
}

Macad::Occt::ShapeFix_Wire::ShapeFix_Wire(Macad::Occt::TopoDS_Wire^ wire, Macad::Occt::TopoDS_Face^ face, double prec)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Wire(*(::TopoDS_Wire*)wire->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, prec);
    System::GC::KeepAlive(wire);
    System::GC::KeepAlive(face);
}

void Macad::Occt::ShapeFix_Wire::ClearModes()
{
    ((::ShapeFix_Wire*)_NativeInstance)->ClearModes();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Wire::ClearStatuses()
{
    ((::ShapeFix_Wire*)_NativeInstance)->ClearStatuses();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Wire::Init(Macad::Occt::TopoDS_Wire^ wire, Macad::Occt::TopoDS_Face^ face, double prec)
{
    ((::ShapeFix_Wire*)_NativeInstance)->Init(*(::TopoDS_Wire*)wire->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, prec);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wire);
    System::GC::KeepAlive(face);
}

void Macad::Occt::ShapeFix_Wire::Init(Macad::Occt::ShapeAnalysis_Wire^ saw)
{
    ((::ShapeFix_Wire*)_NativeInstance)->Init(Handle(::ShapeAnalysis_Wire)(saw->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(saw);
}

void Macad::Occt::ShapeFix_Wire::Load(Macad::Occt::TopoDS_Wire^ wire)
{
    ((::ShapeFix_Wire*)_NativeInstance)->Load(*(::TopoDS_Wire*)wire->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wire);
}

void Macad::Occt::ShapeFix_Wire::SetFace(Macad::Occt::TopoDS_Face^ face)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetFace(*(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(face);
}

void Macad::Occt::ShapeFix_Wire::SetSurface(Macad::Occt::Geom_Surface^ surf)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetSurface(Handle(::Geom_Surface)(surf->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
}

void Macad::Occt::ShapeFix_Wire::SetSurface(Macad::Occt::Geom_Surface^ surf, Macad::Occt::TopLoc_Location^ loc)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetSurface(Handle(::Geom_Surface)(surf->NativeInstance), *(::TopLoc_Location*)loc->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
    System::GC::KeepAlive(loc);
}

void Macad::Occt::ShapeFix_Wire::SetPrecision(double prec)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetPrecision(prec);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Wire::SetMaxTailAngle(double theMaxTailAngle)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetMaxTailAngle(theMaxTailAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Wire::SetMaxTailWidth(double theMaxTailWidth)
{
    ((::ShapeFix_Wire*)_NativeInstance)->SetMaxTailWidth(theMaxTailWidth);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeFix_Wire::IsLoaded()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->IsLoaded();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::IsReady()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->IsReady();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_Wire::NbEdges()
{
    int _result = ((::ShapeFix_Wire*)_NativeInstance)->NbEdges();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Wire^ Macad::Occt::ShapeFix_Wire::Wire()
{
    ::TopoDS_Wire* _result = new ::TopoDS_Wire();
    *_result = ((::ShapeFix_Wire*)_NativeInstance)->Wire();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Wire(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Wire^ Macad::Occt::ShapeFix_Wire::WireAPIMake()
{
    ::TopoDS_Wire* _result = new ::TopoDS_Wire();
    *_result = ((::ShapeFix_Wire*)_NativeInstance)->WireAPIMake();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Wire(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeAnalysis_Wire^ Macad::Occt::ShapeFix_Wire::Analyzer()
{
    Handle(::ShapeAnalysis_Wire) _result = ((::ShapeFix_Wire*)_NativeInstance)->Analyzer();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeAnalysis_Wire::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Face^ Macad::Occt::ShapeFix_Wire::Face()
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = (::TopoDS_Face)((::ShapeFix_Wire*)_NativeInstance)->Face();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_Wire::Perform()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixReorder(bool theModeBoth)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixReorder(theModeBoth);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixReorder()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixReorder(false);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_Wire::FixSmall(bool lockvtx, double precsmall)
{
    int _result = ((::ShapeFix_Wire*)_NativeInstance)->FixSmall(lockvtx, precsmall);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_Wire::FixSmall(bool lockvtx)
{
    int _result = ((::ShapeFix_Wire*)_NativeInstance)->FixSmall(lockvtx, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixConnected(double prec)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixConnected(prec);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixConnected()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixConnected(-1.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixEdgeCurves()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixEdgeCurves();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixDegenerated()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixDegenerated();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixSelfIntersection()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixSelfIntersection();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixLacking(bool force)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixLacking(force);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixLacking()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixLacking(false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixClosed(double prec)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixClosed(prec);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixClosed()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixClosed(-1.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGaps3d()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGaps3d();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGaps2d()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGaps2d();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixReorder(Macad::Occt::ShapeAnalysis_WireOrder^ wi)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixReorder(*(::ShapeAnalysis_WireOrder*)wi->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wi);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixSmall(int num, bool lockvtx, double precsmall)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixSmall(num, lockvtx, precsmall);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixConnected(int num, double prec)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixConnected(num, prec);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixSeam(int num)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixSeam(num);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixShifted()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixShifted();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixDegenerated(int num)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixDegenerated(num);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixLacking(int num, bool force)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixLacking(num, force);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixLacking(int num)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixLacking(num, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixNotchedEdges()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixNotchedEdges();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGap3d(int num, bool convert)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGap3d(num, convert);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGap3d(int num)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGap3d(num, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGap2d(int num, bool convert)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGap2d(num, convert);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixGap2d(int num)
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixGap2d(num, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::FixTails()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->FixTails();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wire::StatusRemovedSegment()
{
    bool _result = ((::ShapeFix_Wire*)_NativeInstance)->StatusRemovedSegment();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeFix_Edge^ Macad::Occt::ShapeFix_Wire::FixEdgeTool()
{
    Handle(::ShapeFix_Edge) _result = ((::ShapeFix_Wire*)_NativeInstance)->FixEdgeTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Edge::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Wire^ Macad::Occt::ShapeFix_Wire::CreateDowncasted(::ShapeFix_Wire* instance)
{
    return gcnew Macad::Occt::ShapeFix_Wire( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Face
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Face::ShapeFix_Face()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Face();
}

Macad::Occt::ShapeFix_Face::ShapeFix_Face(Macad::Occt::TopoDS_Face^ face)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Face(*(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(face);
}

void Macad::Occt::ShapeFix_Face::ClearModes()
{
    ((::ShapeFix_Face*)_NativeInstance)->ClearModes();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Face::Init(Macad::Occt::TopoDS_Face^ face)
{
    ((::ShapeFix_Face*)_NativeInstance)->Init(*(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(face);
}

void Macad::Occt::ShapeFix_Face::Init(Macad::Occt::Geom_Surface^ surf, double preci, bool fwd)
{
    ((::ShapeFix_Face*)_NativeInstance)->Init(Handle(::Geom_Surface)(surf->NativeInstance), preci, fwd);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
}

void Macad::Occt::ShapeFix_Face::Init(Macad::Occt::Geom_Surface^ surf, double preci)
{
    ((::ShapeFix_Face*)_NativeInstance)->Init(Handle(::Geom_Surface)(surf->NativeInstance), preci, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
}

void Macad::Occt::ShapeFix_Face::Init(Macad::Occt::ShapeAnalysis_Surface^ surf, double preci, bool fwd)
{
    ((::ShapeFix_Face*)_NativeInstance)->Init(Handle(::ShapeAnalysis_Surface)(surf->NativeInstance), preci, fwd);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
}

void Macad::Occt::ShapeFix_Face::Init(Macad::Occt::ShapeAnalysis_Surface^ surf, double preci)
{
    ((::ShapeFix_Face*)_NativeInstance)->Init(Handle(::ShapeAnalysis_Surface)(surf->NativeInstance), preci, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(surf);
}

void Macad::Occt::ShapeFix_Face::SetPrecision(double preci)
{
    ((::ShapeFix_Face*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Face::SetMinTolerance(double mintol)
{
    ((::ShapeFix_Face*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Face::SetMaxTolerance(double maxtol)
{
    ((::ShapeFix_Face*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Face^ Macad::Occt::ShapeFix_Face::Face()
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = ((::ShapeFix_Face*)_NativeInstance)->Face();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Face::Result()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Face*)_NativeInstance)->Result();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Face::Add(Macad::Occt::TopoDS_Wire^ wire)
{
    ((::ShapeFix_Face*)_NativeInstance)->Add(*(::TopoDS_Wire*)wire->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wire);
}

bool Macad::Occt::ShapeFix_Face::Perform()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixOrientation()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixOrientation();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixOrientation(Macad::Occt::TopTools_DataMapOfShapeListOfShape^ MapWires)
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixOrientation(*(::TopTools_DataMapOfShapeListOfShape*)MapWires->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(MapWires);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixAddNaturalBound()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixAddNaturalBound();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixMissingSeam()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixMissingSeam();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixSmallAreaWire(bool theIsRemoveSmallFace)
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixSmallAreaWire(theIsRemoveSmallFace);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixLoopWire(Macad::Occt::TopTools_SequenceOfShape^ aResWires)
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixLoopWire(*(::TopTools_SequenceOfShape*)aResWires->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aResWires);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixIntersectingWires()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixIntersectingWires();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixWiresTwoCoincEdges()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixWiresTwoCoincEdges();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixSplitFace(Macad::Occt::TopTools_DataMapOfShapeListOfShape^ MapWires)
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixSplitFace(*(::TopTools_DataMapOfShapeListOfShape*)MapWires->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(MapWires);
    return _result;
}

bool Macad::Occt::ShapeFix_Face::FixPeriodicDegenerated()
{
    bool _result = ((::ShapeFix_Face*)_NativeInstance)->FixPeriodicDegenerated();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeFix_Wire^ Macad::Occt::ShapeFix_Face::FixWireTool()
{
    Handle(::ShapeFix_Wire) _result = ((::ShapeFix_Face*)_NativeInstance)->FixWireTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Wire::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Face^ Macad::Occt::ShapeFix_Face::CreateDowncasted(::ShapeFix_Face* instance)
{
    return gcnew Macad::Occt::ShapeFix_Face( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_FaceConnect
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_FaceConnect::ShapeFix_FaceConnect()
    : Macad::Occt::BaseClass<::ShapeFix_FaceConnect>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_FaceConnect();
}

bool Macad::Occt::ShapeFix_FaceConnect::Add(Macad::Occt::TopoDS_Face^ aFirst, Macad::Occt::TopoDS_Face^ aSecond)
{
    bool _result = ((::ShapeFix_FaceConnect*)_NativeInstance)->Add(*(::TopoDS_Face*)aFirst->NativeInstance, *(::TopoDS_Face*)aSecond->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aFirst);
    System::GC::KeepAlive(aSecond);
    return _result;
}

Macad::Occt::TopoDS_Shell^ Macad::Occt::ShapeFix_FaceConnect::Build(Macad::Occt::TopoDS_Shell^ shell, double sewtoler, double fixtoler)
{
    ::TopoDS_Shell* _result = new ::TopoDS_Shell();
    *_result = ((::ShapeFix_FaceConnect*)_NativeInstance)->Build(*(::TopoDS_Shell*)shell->NativeInstance, sewtoler, fixtoler);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shell(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
    return _return;
}

void Macad::Occt::ShapeFix_FaceConnect::Clear()
{
    ((::ShapeFix_FaceConnect*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeFix_FixSmallFace
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_FixSmallFace::ShapeFix_FixSmallFace()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_FixSmallFace();
}

void Macad::Occt::ShapeFix_FixSmallFace::Init(Macad::Occt::TopoDS_Shape^ S)
{
    ((::ShapeFix_FixSmallFace*)_NativeInstance)->Init(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeFix_FixSmallFace::Perform()
{
    ((::ShapeFix_FixSmallFace*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::FixSpotFace()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixSpotFace();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_FixSmallFace::ReplaceVerticesInCaseOfSpot(Macad::Occt::TopoDS_Face^ F, double tol)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->ReplaceVerticesInCaseOfSpot(*(::TopoDS_Face*)F->NativeInstance, tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::ShapeFix_FixSmallFace::RemoveFacesInCaseOfSpot(Macad::Occt::TopoDS_Face^ F)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->RemoveFacesInCaseOfSpot(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::FixStripFace(bool wasdone)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixStripFace(wasdone);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::FixStripFace()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixStripFace(false);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_FixSmallFace::ReplaceInCaseOfStrip(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopoDS_Edge^ E1, Macad::Occt::TopoDS_Edge^ E2, double tol)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->ReplaceInCaseOfStrip(*(::TopoDS_Face*)F->NativeInstance, *(::TopoDS_Edge*)E1->NativeInstance, *(::TopoDS_Edge*)E2->NativeInstance, tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(E1);
    System::GC::KeepAlive(E2);
    return _result;
}

bool Macad::Occt::ShapeFix_FixSmallFace::RemoveFacesInCaseOfStrip(Macad::Occt::TopoDS_Face^ F)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->RemoveFacesInCaseOfStrip(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _result;
}

Macad::Occt::TopoDS_Edge^ Macad::Occt::ShapeFix_FixSmallFace::ComputeSharedEdgeForStripFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopoDS_Edge^ E1, Macad::Occt::TopoDS_Edge^ E2, Macad::Occt::TopoDS_Face^ F1, double tol)
{
    ::TopoDS_Edge* _result = new ::TopoDS_Edge();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->ComputeSharedEdgeForStripFace(*(::TopoDS_Face*)F->NativeInstance, *(::TopoDS_Edge*)E1->NativeInstance, *(::TopoDS_Edge*)E2->NativeInstance, *(::TopoDS_Face*)F1->NativeInstance, tol);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Edge(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(E1);
    System::GC::KeepAlive(E2);
    System::GC::KeepAlive(F1);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::FixSplitFace(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixSplitFace(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

bool Macad::Occt::ShapeFix_FixSmallFace::SplitOneFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopoDS_Compound^ theSplittedFaces)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->SplitOneFace(*(::TopoDS_Face*)F->NativeInstance, *(::TopoDS_Compound*)theSplittedFaces->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(theSplittedFaces);
    return _result;
}

Macad::Occt::TopoDS_Face^ Macad::Occt::ShapeFix_FixSmallFace::FixFace(Macad::Occt::TopoDS_Face^ F)
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixFace(*(::TopoDS_Face*)F->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::FixShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallFace::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_FixSmallFace::FixPinFace(Macad::Occt::TopoDS_Face^ F)
{
    bool _result = ((::ShapeFix_FixSmallFace*)_NativeInstance)->FixPinFace(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _result;
}

Macad::Occt::ShapeFix_FixSmallFace^ Macad::Occt::ShapeFix_FixSmallFace::CreateDowncasted(::ShapeFix_FixSmallFace* instance)
{
    return gcnew Macad::Occt::ShapeFix_FixSmallFace( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_FixSmallSolid
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_FixSmallSolid::ShapeFix_FixSmallSolid()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_FixSmallSolid();
}

void Macad::Occt::ShapeFix_FixSmallSolid::SetFixMode(int theMode)
{
    ((::ShapeFix_FixSmallSolid*)_NativeInstance)->SetFixMode(theMode);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_FixSmallSolid::SetVolumeThreshold(double theThreshold)
{
    ((::ShapeFix_FixSmallSolid*)_NativeInstance)->SetVolumeThreshold(theThreshold);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_FixSmallSolid::SetVolumeThreshold()
{
    ((::ShapeFix_FixSmallSolid*)_NativeInstance)->SetVolumeThreshold(-1.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_FixSmallSolid::SetWidthFactorThreshold(double theThreshold)
{
    ((::ShapeFix_FixSmallSolid*)_NativeInstance)->SetWidthFactorThreshold(theThreshold);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_FixSmallSolid::SetWidthFactorThreshold()
{
    ((::ShapeFix_FixSmallSolid*)_NativeInstance)->SetWidthFactorThreshold(-1.);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallSolid::Remove(Macad::Occt::TopoDS_Shape^ theShape, Macad::Occt::ShapeBuild_ReShape^ theContext)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallSolid*)_NativeInstance)->Remove(*(::TopoDS_Shape*)theShape->NativeInstance, Handle(::ShapeBuild_ReShape)(theContext->NativeInstance));
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
    System::GC::KeepAlive(theContext);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FixSmallSolid::Merge(Macad::Occt::TopoDS_Shape^ theShape, Macad::Occt::ShapeBuild_ReShape^ theContext)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_FixSmallSolid*)_NativeInstance)->Merge(*(::TopoDS_Shape*)theShape->NativeInstance, Handle(::ShapeBuild_ReShape)(theContext->NativeInstance));
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
    System::GC::KeepAlive(theContext);
    return _return;
}

Macad::Occt::ShapeFix_FixSmallSolid^ Macad::Occt::ShapeFix_FixSmallSolid::CreateDowncasted(::ShapeFix_FixSmallSolid* instance)
{
    return gcnew Macad::Occt::ShapeFix_FixSmallSolid( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_FreeBounds
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_FreeBounds::ShapeFix_FreeBounds()
    : Macad::Occt::BaseClass<::ShapeFix_FreeBounds>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_FreeBounds();
}

Macad::Occt::ShapeFix_FreeBounds::ShapeFix_FreeBounds(Macad::Occt::TopoDS_Shape^ shape, double sewtoler, double closetoler, bool splitclosed, bool splitopen)
    : Macad::Occt::BaseClass<::ShapeFix_FreeBounds>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_FreeBounds(*(::TopoDS_Shape*)shape->NativeInstance, sewtoler, closetoler, splitclosed, splitopen);
    System::GC::KeepAlive(shape);
}

Macad::Occt::ShapeFix_FreeBounds::ShapeFix_FreeBounds(Macad::Occt::TopoDS_Shape^ shape, double closetoler, bool splitclosed, bool splitopen)
    : Macad::Occt::BaseClass<::ShapeFix_FreeBounds>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_FreeBounds(*(::TopoDS_Shape*)shape->NativeInstance, closetoler, splitclosed, splitopen);
    System::GC::KeepAlive(shape);
}

Macad::Occt::TopoDS_Compound^ Macad::Occt::ShapeFix_FreeBounds::GetClosedWires()
{
    ::TopoDS_Compound* _result = new ::TopoDS_Compound();
    *_result = (::TopoDS_Compound)((::ShapeFix_FreeBounds*)_NativeInstance)->GetClosedWires();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Compound(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Compound^ Macad::Occt::ShapeFix_FreeBounds::GetOpenWires()
{
    ::TopoDS_Compound* _result = new ::TopoDS_Compound();
    *_result = (::TopoDS_Compound)((::ShapeFix_FreeBounds*)_NativeInstance)->GetOpenWires();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Compound(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_FreeBounds::GetShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::ShapeFix_FreeBounds*)_NativeInstance)->GetShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_IntersectionTool
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_IntersectionTool::ShapeFix_IntersectionTool(Macad::Occt::ShapeBuild_ReShape^ context, double preci, double maxtol)
    : Macad::Occt::BaseClass<::ShapeFix_IntersectionTool>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_IntersectionTool(Handle(::ShapeBuild_ReShape)(context->NativeInstance), preci, maxtol);
    System::GC::KeepAlive(context);
}

Macad::Occt::ShapeFix_IntersectionTool::ShapeFix_IntersectionTool(Macad::Occt::ShapeBuild_ReShape^ context, double preci)
    : Macad::Occt::BaseClass<::ShapeFix_IntersectionTool>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_IntersectionTool(Handle(::ShapeBuild_ReShape)(context->NativeInstance), preci, 1.);
    System::GC::KeepAlive(context);
}

Macad::Occt::ShapeBuild_ReShape^ Macad::Occt::ShapeFix_IntersectionTool::Context()
{
    Handle(::ShapeBuild_ReShape) _result = ((::ShapeFix_IntersectionTool*)_NativeInstance)->Context();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeBuild_ReShape::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::ShapeFix_IntersectionTool::SplitEdge(Macad::Occt::TopoDS_Edge^ edge, double param, Macad::Occt::TopoDS_Vertex^ vert, Macad::Occt::TopoDS_Face^ face, Macad::Occt::TopoDS_Edge^ newE1, Macad::Occt::TopoDS_Edge^ newE2, double preci)
{
    bool _result = ((::ShapeFix_IntersectionTool*)_NativeInstance)->SplitEdge(*(::TopoDS_Edge*)edge->NativeInstance, param, *(::TopoDS_Vertex*)vert->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, *(::TopoDS_Edge*)newE1->NativeInstance, *(::TopoDS_Edge*)newE2->NativeInstance, preci);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(vert);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(newE1);
    System::GC::KeepAlive(newE2);
    return _result;
}

bool Macad::Occt::ShapeFix_IntersectionTool::CutEdge(Macad::Occt::TopoDS_Edge^ edge, double pend, double cut, Macad::Occt::TopoDS_Face^ face, bool% iscutline)
{
    pin_ptr<bool> pp_iscutline = &iscutline;
    bool _result = ((::ShapeFix_IntersectionTool*)_NativeInstance)->CutEdge(*(::TopoDS_Edge*)edge->NativeInstance, pend, cut, *(::TopoDS_Face*)face->NativeInstance, *(bool*)pp_iscutline);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_IntersectionTool::FixIntersectingWires(Macad::Occt::TopoDS_Face^ face)
{
    bool _result = ((::ShapeFix_IntersectionTool*)_NativeInstance)->FixIntersectingWires(*(::TopoDS_Face*)face->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(face);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Solid
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Solid::ShapeFix_Solid()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Solid();
}

Macad::Occt::ShapeFix_Solid::ShapeFix_Solid(Macad::Occt::TopoDS_Solid^ solid)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Solid(*(::TopoDS_Solid*)solid->NativeInstance);
    System::GC::KeepAlive(solid);
}

void Macad::Occt::ShapeFix_Solid::Init(Macad::Occt::TopoDS_Solid^ solid)
{
    ((::ShapeFix_Solid*)_NativeInstance)->Init(*(::TopoDS_Solid*)solid->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(solid);
}

bool Macad::Occt::ShapeFix_Solid::Perform(Macad::Occt::Message_ProgressRange^ theProgress)
{
    bool _result = ((::ShapeFix_Solid*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theProgress->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theProgress);
    return _result;
}

bool Macad::Occt::ShapeFix_Solid::Perform()
{
    bool _result = ((::ShapeFix_Solid*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Solid^ Macad::Occt::ShapeFix_Solid::SolidFromShell(Macad::Occt::TopoDS_Shell^ shell)
{
    ::TopoDS_Solid* _result = new ::TopoDS_Solid();
    *_result = ((::ShapeFix_Solid*)_NativeInstance)->SolidFromShell(*(::TopoDS_Shell*)shell->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Solid(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Solid::Solid()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Solid*)_NativeInstance)->Solid();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Shell^ Macad::Occt::ShapeFix_Solid::FixShellTool()
{
    Handle(::ShapeFix_Shell) _result = ((::ShapeFix_Solid*)_NativeInstance)->FixShellTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Shell::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Solid::SetPrecision(double preci)
{
    ((::ShapeFix_Solid*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Solid::SetMinTolerance(double mintol)
{
    ((::ShapeFix_Solid*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Solid::SetMaxTolerance(double maxtol)
{
    ((::ShapeFix_Solid*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Solid::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Solid*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Solid^ Macad::Occt::ShapeFix_Solid::CreateDowncasted(::ShapeFix_Solid* instance)
{
    return gcnew Macad::Occt::ShapeFix_Solid( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Shell
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Shell::ShapeFix_Shell()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Shell();
}

Macad::Occt::ShapeFix_Shell::ShapeFix_Shell(Macad::Occt::TopoDS_Shell^ shape)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Shell(*(::TopoDS_Shell*)shape->NativeInstance);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::ShapeFix_Shell::Init(Macad::Occt::TopoDS_Shell^ shell)
{
    ((::ShapeFix_Shell*)_NativeInstance)->Init(*(::TopoDS_Shell*)shell->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
}

bool Macad::Occt::ShapeFix_Shell::Perform(Macad::Occt::Message_ProgressRange^ theProgress)
{
    bool _result = ((::ShapeFix_Shell*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theProgress->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theProgress);
    return _result;
}

bool Macad::Occt::ShapeFix_Shell::Perform()
{
    bool _result = ((::ShapeFix_Shell*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Shell::FixFaceOrientation(Macad::Occt::TopoDS_Shell^ shell, bool isAccountMultiConex, bool NonManifold)
{
    bool _result = ((::ShapeFix_Shell*)_NativeInstance)->FixFaceOrientation(*(::TopoDS_Shell*)shell->NativeInstance, isAccountMultiConex, NonManifold);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
    return _result;
}

bool Macad::Occt::ShapeFix_Shell::FixFaceOrientation(Macad::Occt::TopoDS_Shell^ shell, bool isAccountMultiConex)
{
    bool _result = ((::ShapeFix_Shell*)_NativeInstance)->FixFaceOrientation(*(::TopoDS_Shell*)shell->NativeInstance, isAccountMultiConex, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
    return _result;
}

bool Macad::Occt::ShapeFix_Shell::FixFaceOrientation(Macad::Occt::TopoDS_Shell^ shell)
{
    bool _result = ((::ShapeFix_Shell*)_NativeInstance)->FixFaceOrientation(*(::TopoDS_Shell*)shell->NativeInstance, true, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shell);
    return _result;
}

Macad::Occt::TopoDS_Shell^ Macad::Occt::ShapeFix_Shell::Shell()
{
    ::TopoDS_Shell* _result = new ::TopoDS_Shell();
    *_result = ((::ShapeFix_Shell*)_NativeInstance)->Shell();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shell(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Shell::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Shell*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::ShapeFix_Shell::NbShells()
{
    int _result = ((::ShapeFix_Shell*)_NativeInstance)->NbShells();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Compound^ Macad::Occt::ShapeFix_Shell::ErrorFaces()
{
    ::TopoDS_Compound* _result = new ::TopoDS_Compound();
    *_result = ((::ShapeFix_Shell*)_NativeInstance)->ErrorFaces();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Compound(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Face^ Macad::Occt::ShapeFix_Shell::FixFaceTool()
{
    Handle(::ShapeFix_Face) _result = ((::ShapeFix_Shell*)_NativeInstance)->FixFaceTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Face::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Shell::SetPrecision(double preci)
{
    ((::ShapeFix_Shell*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Shell::SetMinTolerance(double mintol)
{
    ((::ShapeFix_Shell*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Shell::SetMaxTolerance(double maxtol)
{
    ((::ShapeFix_Shell*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Shell::SetNonManifoldFlag(bool isNonManifold)
{
    ((::ShapeFix_Shell*)_NativeInstance)->SetNonManifoldFlag(isNonManifold);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeFix_Shell^ Macad::Occt::ShapeFix_Shell::CreateDowncasted(::ShapeFix_Shell* instance)
{
    return gcnew Macad::Occt::ShapeFix_Shell( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Shape
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Shape::ShapeFix_Shape()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Shape();
}

Macad::Occt::ShapeFix_Shape::ShapeFix_Shape(Macad::Occt::TopoDS_Shape^ shape)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Shape(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::ShapeFix_Shape::Init(Macad::Occt::TopoDS_Shape^ shape)
{
    ((::ShapeFix_Shape*)_NativeInstance)->Init(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
}

bool Macad::Occt::ShapeFix_Shape::Perform(Macad::Occt::Message_ProgressRange^ theProgress)
{
    bool _result = ((::ShapeFix_Shape*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theProgress->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theProgress);
    return _result;
}

bool Macad::Occt::ShapeFix_Shape::Perform()
{
    bool _result = ((::ShapeFix_Shape*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Shape::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Shape*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Solid^ Macad::Occt::ShapeFix_Shape::FixSolidTool()
{
    Handle(::ShapeFix_Solid) _result = ((::ShapeFix_Shape*)_NativeInstance)->FixSolidTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Solid::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Shell^ Macad::Occt::ShapeFix_Shape::FixShellTool()
{
    Handle(::ShapeFix_Shell) _result = ((::ShapeFix_Shape*)_NativeInstance)->FixShellTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Shell::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Face^ Macad::Occt::ShapeFix_Shape::FixFaceTool()
{
    Handle(::ShapeFix_Face) _result = ((::ShapeFix_Shape*)_NativeInstance)->FixFaceTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Face::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Wire^ Macad::Occt::ShapeFix_Shape::FixWireTool()
{
    Handle(::ShapeFix_Wire) _result = ((::ShapeFix_Shape*)_NativeInstance)->FixWireTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Wire::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_Edge^ Macad::Occt::ShapeFix_Shape::FixEdgeTool()
{
    Handle(::ShapeFix_Edge) _result = ((::ShapeFix_Shape*)_NativeInstance)->FixEdgeTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeFix_Edge::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Shape::SetPrecision(double preci)
{
    ((::ShapeFix_Shape*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Shape::SetMinTolerance(double mintol)
{
    ((::ShapeFix_Shape*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Shape::SetMaxTolerance(double maxtol)
{
    ((::ShapeFix_Shape*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeFix_Shape^ Macad::Occt::ShapeFix_Shape::CreateDowncasted(::ShapeFix_Shape* instance)
{
    return gcnew Macad::Occt::ShapeFix_Shape( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_ShapeTolerance
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_ShapeTolerance::ShapeFix_ShapeTolerance()
    : Macad::Occt::BaseClass<::ShapeFix_ShapeTolerance>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_ShapeTolerance();
}

bool Macad::Occt::ShapeFix_ShapeTolerance::LimitTolerance(Macad::Occt::TopoDS_Shape^ shape, double tmin, double tmax, Macad::Occt::TopAbs_ShapeEnum styp)
{
    bool _result = ((::ShapeFix_ShapeTolerance*)_NativeInstance)->LimitTolerance(*(::TopoDS_Shape*)shape->NativeInstance, tmin, tmax, (::TopAbs_ShapeEnum)styp);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _result;
}

bool Macad::Occt::ShapeFix_ShapeTolerance::LimitTolerance(Macad::Occt::TopoDS_Shape^ shape, double tmin, double tmax)
{
    bool _result = ((::ShapeFix_ShapeTolerance*)_NativeInstance)->LimitTolerance(*(::TopoDS_Shape*)shape->NativeInstance, tmin, tmax, TopAbs_SHAPE);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _result;
}

bool Macad::Occt::ShapeFix_ShapeTolerance::LimitTolerance(Macad::Occt::TopoDS_Shape^ shape, double tmin)
{
    bool _result = ((::ShapeFix_ShapeTolerance*)_NativeInstance)->LimitTolerance(*(::TopoDS_Shape*)shape->NativeInstance, tmin, 0., TopAbs_SHAPE);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _result;
}

void Macad::Occt::ShapeFix_ShapeTolerance::SetTolerance(Macad::Occt::TopoDS_Shape^ shape, double preci, Macad::Occt::TopAbs_ShapeEnum styp)
{
    ((::ShapeFix_ShapeTolerance*)_NativeInstance)->SetTolerance(*(::TopoDS_Shape*)shape->NativeInstance, preci, (::TopAbs_ShapeEnum)styp);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::ShapeFix_ShapeTolerance::SetTolerance(Macad::Occt::TopoDS_Shape^ shape, double preci)
{
    ((::ShapeFix_ShapeTolerance*)_NativeInstance)->SetTolerance(*(::TopoDS_Shape*)shape->NativeInstance, preci, TopAbs_SHAPE);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
}



//---------------------------------------------------------------------
//  Class  ShapeFix_SplitCommonVertex
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_SplitCommonVertex::ShapeFix_SplitCommonVertex()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_SplitCommonVertex();
}

void Macad::Occt::ShapeFix_SplitCommonVertex::Init(Macad::Occt::TopoDS_Shape^ S)
{
    ((::ShapeFix_SplitCommonVertex*)_NativeInstance)->Init(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeFix_SplitCommonVertex::Perform()
{
    ((::ShapeFix_SplitCommonVertex*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_SplitCommonVertex::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_SplitCommonVertex*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeFix_SplitCommonVertex^ Macad::Occt::ShapeFix_SplitCommonVertex::CreateDowncasted(::ShapeFix_SplitCommonVertex* instance)
{
    return gcnew Macad::Occt::ShapeFix_SplitCommonVertex( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_SplitTool
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_SplitTool::ShapeFix_SplitTool()
    : Macad::Occt::BaseClass<::ShapeFix_SplitTool>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_SplitTool();
}

bool Macad::Occt::ShapeFix_SplitTool::SplitEdge(Macad::Occt::TopoDS_Edge^ edge, double param, Macad::Occt::TopoDS_Vertex^ vert, Macad::Occt::TopoDS_Face^ face, Macad::Occt::TopoDS_Edge^ newE1, Macad::Occt::TopoDS_Edge^ newE2, double tol3d, double tol2d)
{
    bool _result = ((::ShapeFix_SplitTool*)_NativeInstance)->SplitEdge(*(::TopoDS_Edge*)edge->NativeInstance, param, *(::TopoDS_Vertex*)vert->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, *(::TopoDS_Edge*)newE1->NativeInstance, *(::TopoDS_Edge*)newE2->NativeInstance, tol3d, tol2d);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(vert);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(newE1);
    System::GC::KeepAlive(newE2);
    return _result;
}

bool Macad::Occt::ShapeFix_SplitTool::SplitEdge(Macad::Occt::TopoDS_Edge^ edge, double param1, double param2, Macad::Occt::TopoDS_Vertex^ vert, Macad::Occt::TopoDS_Face^ face, Macad::Occt::TopoDS_Edge^ newE1, Macad::Occt::TopoDS_Edge^ newE2, double tol3d, double tol2d)
{
    bool _result = ((::ShapeFix_SplitTool*)_NativeInstance)->SplitEdge(*(::TopoDS_Edge*)edge->NativeInstance, param1, param2, *(::TopoDS_Vertex*)vert->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, *(::TopoDS_Edge*)newE1->NativeInstance, *(::TopoDS_Edge*)newE2->NativeInstance, tol3d, tol2d);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(vert);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(newE1);
    System::GC::KeepAlive(newE2);
    return _result;
}

bool Macad::Occt::ShapeFix_SplitTool::CutEdge(Macad::Occt::TopoDS_Edge^ edge, double pend, double cut, Macad::Occt::TopoDS_Face^ face, bool% iscutline)
{
    pin_ptr<bool> pp_iscutline = &iscutline;
    bool _result = ((::ShapeFix_SplitTool*)_NativeInstance)->CutEdge(*(::TopoDS_Edge*)edge->NativeInstance, pend, cut, *(::TopoDS_Face*)face->NativeInstance, *(bool*)pp_iscutline);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(face);
    return _result;
}

bool Macad::Occt::ShapeFix_SplitTool::SplitEdge(Macad::Occt::TopoDS_Edge^ edge, double fp, Macad::Occt::TopoDS_Vertex^ V1, double lp, Macad::Occt::TopoDS_Vertex^ V2, Macad::Occt::TopoDS_Face^ face, Macad::Occt::TopTools_SequenceOfShape^ SeqE, int% aNum, Macad::Occt::ShapeBuild_ReShape^ context, double tol3d, double tol2d)
{
    pin_ptr<int> pp_aNum = &aNum;
    bool _result = ((::ShapeFix_SplitTool*)_NativeInstance)->SplitEdge(*(::TopoDS_Edge*)edge->NativeInstance, fp, *(::TopoDS_Vertex*)V1->NativeInstance, lp, *(::TopoDS_Vertex*)V2->NativeInstance, *(::TopoDS_Face*)face->NativeInstance, *(::TopTools_SequenceOfShape*)SeqE->NativeInstance, *(int*)pp_aNum, Handle(::ShapeBuild_ReShape)(context->NativeInstance), tol3d, tol2d);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edge);
    System::GC::KeepAlive(V1);
    System::GC::KeepAlive(V2);
    System::GC::KeepAlive(face);
    System::GC::KeepAlive(SeqE);
    System::GC::KeepAlive(context);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeFix_Wireframe
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_Wireframe::ShapeFix_Wireframe()
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Wireframe();
}

Macad::Occt::ShapeFix_Wireframe::ShapeFix_Wireframe(Macad::Occt::TopoDS_Shape^ shape)
    : Macad::Occt::ShapeFix_Root(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeFix_Wireframe(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::ShapeFix_Wireframe::ClearStatuses()
{
    ((::ShapeFix_Wireframe*)_NativeInstance)->ClearStatuses();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeFix_Wireframe::Load(Macad::Occt::TopoDS_Shape^ shape)
{
    ((::ShapeFix_Wireframe*)_NativeInstance)->Load(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
}

bool Macad::Occt::ShapeFix_Wireframe::FixWireGaps()
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->FixWireGaps();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wireframe::FixSmallEdges()
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->FixSmallEdges();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeFix_Wireframe::CheckSmallEdges(Macad::Occt::TopTools_MapOfShape^ theSmallEdges, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theEdgeToFaces, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theFaceWithSmall, Macad::Occt::TopTools_MapOfShape^ theMultyEdges)
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->CheckSmallEdges(*(::TopTools_MapOfShape*)theSmallEdges->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theEdgeToFaces->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theFaceWithSmall->NativeInstance, *(::TopTools_MapOfShape*)theMultyEdges->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSmallEdges);
    System::GC::KeepAlive(theEdgeToFaces);
    System::GC::KeepAlive(theFaceWithSmall);
    System::GC::KeepAlive(theMultyEdges);
    return _result;
}

bool Macad::Occt::ShapeFix_Wireframe::MergeSmallEdges(Macad::Occt::TopTools_MapOfShape^ theSmallEdges, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theEdgeToFaces, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theFaceWithSmall, Macad::Occt::TopTools_MapOfShape^ theMultyEdges, bool theModeDrop, double theLimitAngle)
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->MergeSmallEdges(*(::TopTools_MapOfShape*)theSmallEdges->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theEdgeToFaces->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theFaceWithSmall->NativeInstance, *(::TopTools_MapOfShape*)theMultyEdges->NativeInstance, theModeDrop, theLimitAngle);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSmallEdges);
    System::GC::KeepAlive(theEdgeToFaces);
    System::GC::KeepAlive(theFaceWithSmall);
    System::GC::KeepAlive(theMultyEdges);
    return _result;
}

bool Macad::Occt::ShapeFix_Wireframe::MergeSmallEdges(Macad::Occt::TopTools_MapOfShape^ theSmallEdges, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theEdgeToFaces, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theFaceWithSmall, Macad::Occt::TopTools_MapOfShape^ theMultyEdges, bool theModeDrop)
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->MergeSmallEdges(*(::TopTools_MapOfShape*)theSmallEdges->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theEdgeToFaces->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theFaceWithSmall->NativeInstance, *(::TopTools_MapOfShape*)theMultyEdges->NativeInstance, theModeDrop, -1);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSmallEdges);
    System::GC::KeepAlive(theEdgeToFaces);
    System::GC::KeepAlive(theFaceWithSmall);
    System::GC::KeepAlive(theMultyEdges);
    return _result;
}

bool Macad::Occt::ShapeFix_Wireframe::MergeSmallEdges(Macad::Occt::TopTools_MapOfShape^ theSmallEdges, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theEdgeToFaces, Macad::Occt::TopTools_DataMapOfShapeListOfShape^ theFaceWithSmall, Macad::Occt::TopTools_MapOfShape^ theMultyEdges)
{
    bool _result = ((::ShapeFix_Wireframe*)_NativeInstance)->MergeSmallEdges(*(::TopTools_MapOfShape*)theSmallEdges->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theEdgeToFaces->NativeInstance, *(::TopTools_DataMapOfShapeListOfShape*)theFaceWithSmall->NativeInstance, *(::TopTools_MapOfShape*)theMultyEdges->NativeInstance, false, -1);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSmallEdges);
    System::GC::KeepAlive(theEdgeToFaces);
    System::GC::KeepAlive(theFaceWithSmall);
    System::GC::KeepAlive(theMultyEdges);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeFix_Wireframe::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeFix_Wireframe*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeFix_Wireframe::SetLimitAngle(double theLimitAngle)
{
    ((::ShapeFix_Wireframe*)_NativeInstance)->SetLimitAngle(theLimitAngle);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeFix_Wireframe::LimitAngle()
{
    double _result = ((::ShapeFix_Wireframe*)_NativeInstance)->LimitAngle();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeFix_Wireframe^ Macad::Occt::ShapeFix_Wireframe::CreateDowncasted(::ShapeFix_Wireframe* instance)
{
    return gcnew Macad::Occt::ShapeFix_Wireframe( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeFix_WireVertex
//---------------------------------------------------------------------

Macad::Occt::ShapeFix_WireVertex::ShapeFix_WireVertex()
    : Macad::Occt::BaseClass<::ShapeFix_WireVertex>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeFix_WireVertex();
}

void Macad::Occt::ShapeFix_WireVertex::Init(Macad::Occt::TopoDS_Wire^ wire, double preci)
{
    ((::ShapeFix_WireVertex*)_NativeInstance)->Init(*(::TopoDS_Wire*)wire->NativeInstance, preci);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wire);
}

void Macad::Occt::ShapeFix_WireVertex::Init(Macad::Occt::ShapeAnalysis_WireVertex^ sawv)
{
    ((::ShapeFix_WireVertex*)_NativeInstance)->Init(*(::ShapeAnalysis_WireVertex*)sawv->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(sawv);
}

Macad::Occt::ShapeAnalysis_WireVertex^ Macad::Occt::ShapeFix_WireVertex::Analyzer()
{
    ::ShapeAnalysis_WireVertex* _result = new ::ShapeAnalysis_WireVertex();
    *_result = (::ShapeAnalysis_WireVertex)((::ShapeFix_WireVertex*)_NativeInstance)->Analyzer();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::ShapeAnalysis_WireVertex(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Wire^ Macad::Occt::ShapeFix_WireVertex::Wire()
{
    ::TopoDS_Wire* _result = new ::TopoDS_Wire();
    *_result = ((::ShapeFix_WireVertex*)_NativeInstance)->Wire();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Wire(_result);
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::ShapeFix_WireVertex::FixSame()
{
    int _result = ((::ShapeFix_WireVertex*)_NativeInstance)->FixSame();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::ShapeFix_WireVertex::Fix()
{
    int _result = ((::ShapeFix_WireVertex*)_NativeInstance)->Fix();
    System::GC::KeepAlive(this);
    return _result;
}


