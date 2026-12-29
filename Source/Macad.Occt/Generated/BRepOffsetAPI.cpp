// Generated wrapper code for package BRepOffsetAPI

#include "OcctPCH.h"
#include "BRepOffsetAPI.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "TopTools.h"
#include "TColStd.h"
#include "TopoDS.h"
#include "gp.h"
#include "Message.h"
#include "BRepBuilderAPI.h"
#include "Geom.h"
#include "GeomAbs.h"
#include "BRepFill.h"
#include "BRepOffset.h"


//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_SequenceOfSequenceOfShape
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::BRepOffsetAPI_SequenceOfSequenceOfShape()
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfShape>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfShape();
}

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::BRepOffsetAPI_SequenceOfSequenceOfShape(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfShape>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfShape(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Size()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Length()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Lower()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Upper()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::IsEmpty()
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Reverse()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Exchange(int I, int J)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Exchange(I, J);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Clear()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Assign(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape^ theOther)
{
    ::BRepOffsetAPI_SequenceOfSequenceOfShape* _result = new ::BRepOffsetAPI_SequenceOfSequenceOfShape();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Assign(*(::BRepOffsetAPI_SequenceOfSequenceOfShape*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Remove(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator^ thePosition)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Remove(*(::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)thePosition->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Append(Macad::Occt::TopTools_SequenceOfShape^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Append(*(::TopTools_SequenceOfShape*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Prepend(Macad::Occt::TopTools_SequenceOfShape^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Prepend(*(::TopTools_SequenceOfShape*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::InsertBefore(int theIndex, Macad::Occt::TopTools_SequenceOfShape^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->InsertBefore(theIndex, *(::TopTools_SequenceOfShape*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::InsertAfter(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator^ thePosition, Macad::Occt::TopTools_SequenceOfShape^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->InsertAfter(*(::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)thePosition->NativeInstance, *(::TopTools_SequenceOfShape*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Split(int theIndex, Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape^ theSeq)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Split(theIndex, *(::BRepOffsetAPI_SequenceOfSequenceOfShape*)theSeq->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSeq);
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::First()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::ChangeFirst()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Last()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::ChangeLast()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Value(int theIndex)
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::ChangeValue(int theIndex)
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::SetValue(int theIndex, Macad::Occt::TopTools_SequenceOfShape^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape*)_NativeInstance)->SetValue(theIndex, *(::TopTools_SequenceOfShape*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

System::Collections::Generic::IEnumerator<Macad::Occt::TopTools_SequenceOfShape^>^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::TopTools_SequenceOfShape^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::TopTools_SequenceOfShape^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::Iterator()
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator();
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::More()
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::Next()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::Value()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::ChangeValue()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::IsEqual(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator^ theOther)
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)_NativeInstance)->IsEqual(*(::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfShape::Iterator::GetType();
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
//  Class  BRepOffsetAPI_SequenceOfSequenceOfReal
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::BRepOffsetAPI_SequenceOfSequenceOfReal()
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfReal>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfReal();
}

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::BRepOffsetAPI_SequenceOfSequenceOfReal(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfReal>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfReal(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Size()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Length()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Lower()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Upper()
{
    int _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::IsEmpty()
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Reverse()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Exchange(int I, int J)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Exchange(I, J);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Clear()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Assign(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal^ theOther)
{
    ::BRepOffsetAPI_SequenceOfSequenceOfReal* _result = new ::BRepOffsetAPI_SequenceOfSequenceOfReal();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Assign(*(::BRepOffsetAPI_SequenceOfSequenceOfReal*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Remove(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator^ thePosition)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Remove(*(::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)thePosition->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Append(Macad::Occt::TColStd_SequenceOfReal^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Append(*(::TColStd_SequenceOfReal*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Prepend(Macad::Occt::TColStd_SequenceOfReal^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Prepend(*(::TColStd_SequenceOfReal*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::InsertBefore(int theIndex, Macad::Occt::TColStd_SequenceOfReal^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->InsertBefore(theIndex, *(::TColStd_SequenceOfReal*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::InsertAfter(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator^ thePosition, Macad::Occt::TColStd_SequenceOfReal^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->InsertAfter(*(::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)thePosition->NativeInstance, *(::TColStd_SequenceOfReal*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Split(int theIndex, Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal^ theSeq)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Split(theIndex, *(::BRepOffsetAPI_SequenceOfSequenceOfReal*)theSeq->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSeq);
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::First()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = (::TColStd_SequenceOfReal)((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::ChangeFirst()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Last()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = (::TColStd_SequenceOfReal)((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::ChangeLast()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Value(int theIndex)
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = (::TColStd_SequenceOfReal)((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::ChangeValue(int theIndex)
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::SetValue(int theIndex, Macad::Occt::TColStd_SequenceOfReal^ theItem)
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal*)_NativeInstance)->SetValue(theIndex, *(::TColStd_SequenceOfReal*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

System::Collections::Generic::IEnumerator<Macad::Occt::TColStd_SequenceOfReal^>^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::TColStd_SequenceOfReal^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::TColStd_SequenceOfReal^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::Iterator()
    : Macad::Occt::BaseClass<::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator();
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::More()
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::Next()
{
    ((::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::Value()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = (::TColStd_SequenceOfReal)((::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_SequenceOfReal^ Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::ChangeValue()
{
    ::TColStd_SequenceOfReal* _result = new ::TColStd_SequenceOfReal();
    *_result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_SequenceOfReal(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::IsEqual(Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator^ theOther)
{
    bool _result = ((::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)_NativeInstance)->IsEqual(*(::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::BRepOffsetAPI_SequenceOfSequenceOfReal::Iterator::GetType();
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
//  Class  BRepOffsetAPI_DraftAngle
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_DraftAngle::BRepOffsetAPI_DraftAngle()
    : Macad::Occt::BRepBuilderAPI_ModifyShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_DraftAngle();
}

Macad::Occt::BRepOffsetAPI_DraftAngle::BRepOffsetAPI_DraftAngle(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::BRepBuilderAPI_ModifyShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_DraftAngle(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Clear()
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Init(Macad::Occt::TopoDS_Shape^ S)
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Init(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Add(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Dir Direction, double Angle, Macad::Occt::Pln NeutralPlane, bool Flag)
{
    pin_ptr<Macad::Occt::Dir> pp_Direction = &Direction;
    pin_ptr<Macad::Occt::Pln> pp_NeutralPlane = &NeutralPlane;
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Add(*(::TopoDS_Face*)F->NativeInstance, *(gp_Dir*)pp_Direction, Angle, *(gp_Pln*)pp_NeutralPlane, Flag);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Add(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Dir Direction, double Angle, Macad::Occt::Pln NeutralPlane)
{
    pin_ptr<Macad::Occt::Dir> pp_Direction = &Direction;
    pin_ptr<Macad::Occt::Pln> pp_NeutralPlane = &NeutralPlane;
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Add(*(::TopoDS_Face*)F->NativeInstance, *(gp_Dir*)pp_Direction, Angle, *(gp_Pln*)pp_NeutralPlane, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

bool Macad::Occt::BRepOffsetAPI_DraftAngle::AddDone()
{
    bool _result = ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->AddDone();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Remove(Macad::Occt::TopoDS_Face^ F)
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Remove(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_DraftAngle::ProblematicShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->ProblematicShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_DraftAngle::ConnectedFaces(Macad::Occt::TopoDS_Face^ F)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->ConnectedFaces(*(::TopoDS_Face*)F->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_DraftAngle::ModifiedFaces()
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->ModifiedFaces();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::Build()
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_DraftAngle::CorrectWires()
{
    ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->CorrectWires();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_DraftAngle::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_DraftAngle::Modified(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->Modified(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_DraftAngle::ModifiedShape(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_DraftAngle*)_NativeInstance)->ModifiedShape(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_FindContigousEdges
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_FindContigousEdges::BRepOffsetAPI_FindContigousEdges(double tolerance, bool option)
    : Macad::Occt::BaseClass<::BRepOffsetAPI_FindContigousEdges>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_FindContigousEdges(tolerance, option);
}

Macad::Occt::BRepOffsetAPI_FindContigousEdges::BRepOffsetAPI_FindContigousEdges(double tolerance)
    : Macad::Occt::BaseClass<::BRepOffsetAPI_FindContigousEdges>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_FindContigousEdges(tolerance, true);
}

Macad::Occt::BRepOffsetAPI_FindContigousEdges::BRepOffsetAPI_FindContigousEdges()
    : Macad::Occt::BaseClass<::BRepOffsetAPI_FindContigousEdges>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_FindContigousEdges(9.9999999999999995E-7, true);
}

void Macad::Occt::BRepOffsetAPI_FindContigousEdges::Init(double tolerance, bool option)
{
    ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->Init(tolerance, option);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_FindContigousEdges::Add(Macad::Occt::TopoDS_Shape^ shape)
{
    ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->Add(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
}

void Macad::Occt::BRepOffsetAPI_FindContigousEdges::Perform()
{
    ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
}

int Macad::Occt::BRepOffsetAPI_FindContigousEdges::NbContigousEdges()
{
    int _result = ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->NbContigousEdges();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Edge^ Macad::Occt::BRepOffsetAPI_FindContigousEdges::ContigousEdge(int index)
{
    ::TopoDS_Edge* _result = new ::TopoDS_Edge();
    *_result = (::TopoDS_Edge)((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->ContigousEdge(index);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Edge(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_FindContigousEdges::ContigousEdgeCouple(int index)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->ContigousEdgeCouple(index);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Edge^ Macad::Occt::BRepOffsetAPI_FindContigousEdges::SectionToBoundary(Macad::Occt::TopoDS_Edge^ section)
{
    ::TopoDS_Edge* _result = new ::TopoDS_Edge();
    *_result = (::TopoDS_Edge)((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->SectionToBoundary(*(::TopoDS_Edge*)section->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Edge(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(section);
    return _return;
}

int Macad::Occt::BRepOffsetAPI_FindContigousEdges::NbDegeneratedShapes()
{
    int _result = ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->NbDegeneratedShapes();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_FindContigousEdges::DegeneratedShape(int index)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->DegeneratedShape(index);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_FindContigousEdges::IsDegenerated(Macad::Occt::TopoDS_Shape^ shape)
{
    bool _result = ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->IsDegenerated(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_FindContigousEdges::IsModified(Macad::Occt::TopoDS_Shape^ shape)
{
    bool _result = ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->IsModified(*(::TopoDS_Shape*)shape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_FindContigousEdges::Modified(Macad::Occt::TopoDS_Shape^ shape)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->Modified(*(::TopoDS_Shape*)shape->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_FindContigousEdges::Dump()
{
    ((::BRepOffsetAPI_FindContigousEdges*)_NativeInstance)->Dump();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeDraft
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeDraft::BRepOffsetAPI_MakeDraft(Macad::Occt::TopoDS_Shape^ Shape, Macad::Occt::Dir Dir, double Angle)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Dir> pp_Dir = &Dir;
    _NativeInstance = new ::BRepOffsetAPI_MakeDraft(*(::TopoDS_Shape*)Shape->NativeInstance, *(gp_Dir*)pp_Dir, Angle);
    System::GC::KeepAlive(Shape);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetOptions(Macad::Occt::BRepBuilderAPI_TransitionMode Style, double AngleMin, double AngleMax)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetOptions((::BRepBuilderAPI_TransitionMode)Style, AngleMin, AngleMax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetOptions(Macad::Occt::BRepBuilderAPI_TransitionMode Style, double AngleMin)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetOptions((::BRepBuilderAPI_TransitionMode)Style, AngleMin, 3.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetOptions(Macad::Occt::BRepBuilderAPI_TransitionMode Style)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetOptions((::BRepBuilderAPI_TransitionMode)Style, 0.01, 3.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetOptions()
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetOptions(BRepBuilderAPI_RightCorner, 0.01, 3.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetDraft(bool IsInternal)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetDraft(IsInternal);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::SetDraft()
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->SetDraft(false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::Perform(double LengthMax)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Perform(LengthMax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::Perform(Macad::Occt::Geom_Surface^ Surface, bool KeepInsideSurface)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Perform(Handle(::Geom_Surface)(Surface->NativeInstance), KeepInsideSurface);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Surface);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::Perform(Macad::Occt::Geom_Surface^ Surface)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Perform(Handle(::Geom_Surface)(Surface->NativeInstance), true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Surface);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::Perform(Macad::Occt::TopoDS_Shape^ StopShape, bool KeepOutSide)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Perform(*(::TopoDS_Shape*)StopShape->NativeInstance, KeepOutSide);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(StopShape);
}

void Macad::Occt::BRepOffsetAPI_MakeDraft::Perform(Macad::Occt::TopoDS_Shape^ StopShape)
{
    ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Perform(*(::TopoDS_Shape*)StopShape->NativeInstance, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(StopShape);
}

Macad::Occt::TopoDS_Shell^ Macad::Occt::BRepOffsetAPI_MakeDraft::Shell()
{
    ::TopoDS_Shell* _result = new ::TopoDS_Shell();
    *_result = ((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Shell();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shell(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeDraft::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeDraft*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeEvolved
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved();
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf, bool theIsSolid, bool theIsProfOnSpine, double theTol, bool theIsVolume, bool theRunInParallel)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, theIsSolid, theIsProfOnSpine, theTol, theIsVolume, theRunInParallel);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf, bool theIsSolid, bool theIsProfOnSpine, double theTol, bool theIsVolume)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, theIsSolid, theIsProfOnSpine, theTol, theIsVolume, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf, bool theIsSolid, bool theIsProfOnSpine, double theTol)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, theIsSolid, theIsProfOnSpine, theTol, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf, bool theIsSolid, bool theIsProfOnSpine)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, theIsSolid, theIsProfOnSpine, 9.9999999999999995E-8, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf, bool theIsSolid)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, theIsSolid, false, 9.9999999999999995E-8, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType, bool theIsAxeProf)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, theIsAxeProf, false, false, 9.9999999999999995E-8, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile, Macad::Occt::GeomAbs_JoinType theJoinType)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, (::GeomAbs_JoinType)theJoinType, true, false, false, 9.9999999999999995E-8, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepOffsetAPI_MakeEvolved::BRepOffsetAPI_MakeEvolved(Macad::Occt::TopoDS_Shape^ theSpine, Macad::Occt::TopoDS_Wire^ theProfile)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeEvolved(*(::TopoDS_Shape*)theSpine->NativeInstance, *(::TopoDS_Wire*)theProfile->NativeInstance, GeomAbs_Arc, true, false, false, 9.9999999999999995E-8, false, false);
    System::GC::KeepAlive(theSpine);
    System::GC::KeepAlive(theProfile);
}

Macad::Occt::BRepFill_Evolved^ Macad::Occt::BRepOffsetAPI_MakeEvolved::Evolved()
{
    ::BRepFill_Evolved* _result = new ::BRepFill_Evolved();
    *_result = (::BRepFill_Evolved)((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->Evolved();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepFill_Evolved(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_MakeEvolved::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeEvolved::Build()
{
    ((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeEvolved::GeneratedShapes(Macad::Occt::TopoDS_Shape^ SpineShape, Macad::Occt::TopoDS_Shape^ ProfShape)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->GeneratedShapes(*(::TopoDS_Shape*)SpineShape->NativeInstance, *(::TopoDS_Shape*)ProfShape->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SpineShape);
    System::GC::KeepAlive(ProfShape);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakeEvolved::Top()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->Top();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakeEvolved::Bottom()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_MakeEvolved*)_NativeInstance)->Bottom();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeFilling
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d, double Tol3d, double TolAng, double TolCurv, int MaxDeg, int MaxSegments)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, Tol3d, TolAng, TolCurv, MaxDeg, MaxSegments);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d, double Tol3d, double TolAng, double TolCurv, int MaxDeg)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, Tol3d, TolAng, TolCurv, MaxDeg, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d, double Tol3d, double TolAng, double TolCurv)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, Tol3d, TolAng, TolCurv, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d, double Tol3d, double TolAng)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, Tol3d, TolAng, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d, double Tol3d)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, Tol3d, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie, double Tol2d)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, Tol2d, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, Anisotropie, 1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur, int NbIter)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, NbIter, false, 1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree, int NbPtsOnCur)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, NbPtsOnCur, 2, false, 1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling(int Degree)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(Degree, 15, 2, false, 1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

Macad::Occt::BRepOffsetAPI_MakeFilling::BRepOffsetAPI_MakeFilling()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeFilling(3, 15, 2, false, 1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001, 8, 9);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetConstrParam(double Tol2d, double Tol3d, double TolAng, double TolCurv)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetConstrParam(Tol2d, Tol3d, TolAng, TolCurv);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetConstrParam(double Tol2d, double Tol3d, double TolAng)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetConstrParam(Tol2d, Tol3d, TolAng, 0.10000000000000001);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetConstrParam(double Tol2d, double Tol3d)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetConstrParam(Tol2d, Tol3d, 0.01, 0.10000000000000001);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetConstrParam(double Tol2d)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetConstrParam(Tol2d, 1.0E-4, 0.01, 0.10000000000000001);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetConstrParam()
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetConstrParam(1.0000000000000001E-5, 1.0E-4, 0.01, 0.10000000000000001);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetResolParam(int Degree, int NbPtsOnCur, int NbIter, bool Anisotropie)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetResolParam(Degree, NbPtsOnCur, NbIter, Anisotropie);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetResolParam(int Degree, int NbPtsOnCur, int NbIter)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetResolParam(Degree, NbPtsOnCur, NbIter, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetResolParam(int Degree, int NbPtsOnCur)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetResolParam(Degree, NbPtsOnCur, 2, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetResolParam(int Degree)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetResolParam(Degree, 15, 2, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetResolParam()
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetResolParam(3, 15, 2, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetApproxParam(int MaxDeg, int MaxSegments)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetApproxParam(MaxDeg, MaxSegments);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetApproxParam(int MaxDeg)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetApproxParam(MaxDeg, 9);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::SetApproxParam()
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->SetApproxParam(8, 9);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::LoadInitSurface(Macad::Occt::TopoDS_Face^ Surf)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->LoadInitSurface(*(::TopoDS_Face*)Surf->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Surf);
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::TopoDS_Edge^ Constr, Macad::Occt::GeomAbs_Shape Order, bool IsBound)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(::TopoDS_Edge*)Constr->NativeInstance, (::GeomAbs_Shape)Order, IsBound);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Constr);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::TopoDS_Edge^ Constr, Macad::Occt::GeomAbs_Shape Order)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(::TopoDS_Edge*)Constr->NativeInstance, (::GeomAbs_Shape)Order, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Constr);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::TopoDS_Edge^ Constr, Macad::Occt::TopoDS_Face^ Support, Macad::Occt::GeomAbs_Shape Order, bool IsBound)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(::TopoDS_Edge*)Constr->NativeInstance, *(::TopoDS_Face*)Support->NativeInstance, (::GeomAbs_Shape)Order, IsBound);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Constr);
    System::GC::KeepAlive(Support);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::TopoDS_Edge^ Constr, Macad::Occt::TopoDS_Face^ Support, Macad::Occt::GeomAbs_Shape Order)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(::TopoDS_Edge*)Constr->NativeInstance, *(::TopoDS_Face*)Support->NativeInstance, (::GeomAbs_Shape)Order, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Constr);
    System::GC::KeepAlive(Support);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::TopoDS_Face^ Support, Macad::Occt::GeomAbs_Shape Order)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(::TopoDS_Face*)Support->NativeInstance, (::GeomAbs_Shape)Order);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Support);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(Macad::Occt::Pnt Point)
{
    pin_ptr<Macad::Occt::Pnt> pp_Point = &Point;
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(*(gp_Pnt*)pp_Point);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::BRepOffsetAPI_MakeFilling::Add(double U, double V, Macad::Occt::TopoDS_Face^ Support, Macad::Occt::GeomAbs_Shape Order)
{
    int _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Add(U, V, *(::TopoDS_Face*)Support->NativeInstance, (::GeomAbs_Shape)Order);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Support);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeFilling::Build()
{
    ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepOffsetAPI_MakeFilling::IsDone()
{
    bool _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeFilling::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G0Error()
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G0Error();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G1Error()
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G1Error();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G2Error()
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G2Error();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G0Error(int Index)
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G0Error(Index);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G1Error(int Index)
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G1Error(Index);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepOffsetAPI_MakeFilling::G2Error(int Index)
{
    double _result = ((::BRepOffsetAPI_MakeFilling*)_NativeInstance)->G2Error(Index);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeOffset
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset();
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Face^ Spine, Macad::Occt::GeomAbs_JoinType Join, bool IsOpenResult)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Face*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, IsOpenResult);
    System::GC::KeepAlive(Spine);
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Face^ Spine, Macad::Occt::GeomAbs_JoinType Join)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Face*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, false);
    System::GC::KeepAlive(Spine);
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Face^ Spine)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Face*)Spine->NativeInstance, GeomAbs_Arc, false);
    System::GC::KeepAlive(Spine);
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Wire^ Spine, Macad::Occt::GeomAbs_JoinType Join, bool IsOpenResult)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Wire*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, IsOpenResult);
    System::GC::KeepAlive(Spine);
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Wire^ Spine, Macad::Occt::GeomAbs_JoinType Join)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Wire*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, false);
    System::GC::KeepAlive(Spine);
}

Macad::Occt::BRepOffsetAPI_MakeOffset::BRepOffsetAPI_MakeOffset(Macad::Occt::TopoDS_Wire^ Spine)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffset(*(::TopoDS_Wire*)Spine->NativeInstance, GeomAbs_Arc, false);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init(Macad::Occt::TopoDS_Face^ Spine, Macad::Occt::GeomAbs_JoinType Join, bool IsOpenResult)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init(*(::TopoDS_Face*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, IsOpenResult);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init(Macad::Occt::TopoDS_Face^ Spine, Macad::Occt::GeomAbs_JoinType Join)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init(*(::TopoDS_Face*)Spine->NativeInstance, (::GeomAbs_JoinType)Join, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init(Macad::Occt::TopoDS_Face^ Spine)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init(*(::TopoDS_Face*)Spine->NativeInstance, GeomAbs_Arc, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init(Macad::Occt::GeomAbs_JoinType Join, bool IsOpenResult)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init((::GeomAbs_JoinType)Join, IsOpenResult);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init(Macad::Occt::GeomAbs_JoinType Join)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init((::GeomAbs_JoinType)Join, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Init()
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Init(GeomAbs_Arc, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::SetApprox(bool ToApprox)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->SetApprox(ToApprox);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::AddWire(Macad::Occt::TopoDS_Wire^ Spine)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->AddWire(*(::TopoDS_Wire*)Spine->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Perform(double Offset, double Alt)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Perform(Offset, Alt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Perform(double Offset)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Perform(Offset, 0.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeOffset::Build()
{
    ((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeOffset::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeOffset*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopoDS_Face^ Macad::Occt::BRepOffsetAPI_MakeOffset::ConvertFace(Macad::Occt::TopoDS_Face^ theFace, double theAngleTolerance)
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = ::BRepOffsetAPI_MakeOffset::ConvertFace(*(::TopoDS_Face*)theFace->NativeInstance, theAngleTolerance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(theFace);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeOffsetShape
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeOffsetShape::BRepOffsetAPI_MakeOffsetShape()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeOffsetShape();
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformBySimple(Macad::Occt::TopoDS_Shape^ theS, double theOffsetValue)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformBySimple(*(::TopoDS_Shape*)theS->NativeInstance, theOffsetValue);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theS);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join, bool RemoveIntEdges, Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, RemoveIntEdges, *(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join, bool RemoveIntEdges)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, RemoveIntEdges, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, false, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::PerformByJoin(Macad::Occt::TopoDS_Shape^ S, double Offset, double Tol)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->PerformByJoin(*(::TopoDS_Shape*)S->NativeInstance, Offset, Tol, BRepOffset_Skin, false, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

Macad::Occt::BRepOffset_MakeOffset^ Macad::Occt::BRepOffsetAPI_MakeOffsetShape::MakeOffset()
{
    ::BRepOffset_MakeOffset* _result = new ::BRepOffset_MakeOffset();
    *_result = (::BRepOffset_MakeOffset)((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->MakeOffset();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepOffset_MakeOffset(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeOffsetShape::Build()
{
    ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeOffsetShape::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeOffsetShape::Modified(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->Modified(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_MakeOffsetShape::IsDeleted(Macad::Occt::TopoDS_Shape^ S)
{
    bool _result = ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->IsDeleted(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _result;
}

Macad::Occt::GeomAbs_JoinType Macad::Occt::BRepOffsetAPI_MakeOffsetShape::GetJoinType()
{
    ::GeomAbs_JoinType _result = ((::BRepOffsetAPI_MakeOffsetShape*)_NativeInstance)->GetJoinType();
    auto _return = (Macad::Occt::GeomAbs_JoinType)_result;
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakePipe
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakePipe::BRepOffsetAPI_MakePipe(Macad::Occt::TopoDS_Wire^ Spine, Macad::Occt::TopoDS_Shape^ Profile)
    : Macad::Occt::BRepPrimAPI_MakeSweep(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakePipe(*(::TopoDS_Wire*)Spine->NativeInstance, *(::TopoDS_Shape*)Profile->NativeInstance);
    System::GC::KeepAlive(Spine);
    System::GC::KeepAlive(Profile);
}

Macad::Occt::BRepFill_Pipe^ Macad::Occt::BRepOffsetAPI_MakePipe::Pipe()
{
    ::BRepFill_Pipe* _result = new ::BRepFill_Pipe();
    *_result = (::BRepFill_Pipe)((::BRepOffsetAPI_MakePipe*)_NativeInstance)->Pipe();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepFill_Pipe(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_MakePipe::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakePipe::Build()
{
    ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakePipe::FirstShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->FirstShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakePipe::LastShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->LastShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakePipe::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakePipe*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakePipe::Generated(Macad::Occt::TopoDS_Shape^ SSpine, Macad::Occt::TopoDS_Shape^ SProfile)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->Generated(*(::TopoDS_Shape*)SSpine->NativeInstance, *(::TopoDS_Shape*)SProfile->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SSpine);
    System::GC::KeepAlive(SProfile);
    return _return;
}

double Macad::Occt::BRepOffsetAPI_MakePipe::ErrorOnSurface()
{
    double _result = ((::BRepOffsetAPI_MakePipe*)_NativeInstance)->ErrorOnSurface();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakePipeShell
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakePipeShell::BRepOffsetAPI_MakePipeShell(Macad::Occt::TopoDS_Wire^ Spine)
    : Macad::Occt::BRepPrimAPI_MakeSweep(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakePipeShell(*(::TopoDS_Wire*)Spine->NativeInstance);
    System::GC::KeepAlive(Spine);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(bool IsFrenet)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(IsFrenet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode()
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetDiscreteMode()
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetDiscreteMode();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(Macad::Occt::Ax2 Axe)
{
    pin_ptr<Macad::Occt::Ax2> pp_Axe = &Axe;
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(*(gp_Ax2*)pp_Axe);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(Macad::Occt::Dir BiNormal)
{
    pin_ptr<Macad::Occt::Dir> pp_BiNormal = &BiNormal;
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(*(gp_Dir*)pp_BiNormal);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(Macad::Occt::TopoDS_Shape^ SpineSupport)
{
    bool _result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(*(::TopoDS_Shape*)SpineSupport->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SpineSupport);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(Macad::Occt::TopoDS_Wire^ AuxiliarySpine, bool CurvilinearEquivalence, Macad::Occt::BRepFill_TypeOfContact KeepContact)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(*(::TopoDS_Wire*)AuxiliarySpine->NativeInstance, CurvilinearEquivalence, (::BRepFill_TypeOfContact)KeepContact);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(AuxiliarySpine);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMode(Macad::Occt::TopoDS_Wire^ AuxiliarySpine, bool CurvilinearEquivalence)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMode(*(::TopoDS_Wire*)AuxiliarySpine->NativeInstance, CurvilinearEquivalence, BRepFill_NoContact);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(AuxiliarySpine);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile, bool WithContact, bool WithCorrection)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, WithContact, WithCorrection);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile, bool WithContact)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, WithContact, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, false, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile, Macad::Occt::TopoDS_Vertex^ Location, bool WithContact, bool WithCorrection)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, *(::TopoDS_Vertex*)Location->NativeInstance, WithContact, WithCorrection);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
    System::GC::KeepAlive(Location);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile, Macad::Occt::TopoDS_Vertex^ Location, bool WithContact)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, *(::TopoDS_Vertex*)Location->NativeInstance, WithContact, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
    System::GC::KeepAlive(Location);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Add(Macad::Occt::TopoDS_Shape^ Profile, Macad::Occt::TopoDS_Vertex^ Location)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Add(*(::TopoDS_Shape*)Profile->NativeInstance, *(::TopoDS_Vertex*)Location->NativeInstance, false, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
    System::GC::KeepAlive(Location);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Delete(Macad::Occt::TopoDS_Shape^ Profile)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Delete(*(::TopoDS_Shape*)Profile->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Profile);
}

bool Macad::Occt::BRepOffsetAPI_MakePipeShell::IsReady()
{
    bool _result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->IsReady();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::BRepBuilderAPI_PipeError Macad::Occt::BRepOffsetAPI_MakePipeShell::GetStatus()
{
    ::BRepBuilderAPI_PipeError _result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->GetStatus();
    auto _return = (Macad::Occt::BRepBuilderAPI_PipeError)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTolerance(double Tol3d, double BoundTol, double TolAngular)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTolerance(Tol3d, BoundTol, TolAngular);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTolerance(double Tol3d, double BoundTol)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTolerance(Tol3d, BoundTol, 0.01);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTolerance(double Tol3d)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTolerance(Tol3d, 1.0E-4, 0.01);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTolerance()
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTolerance(1.0E-4, 1.0E-4, 0.01);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMaxDegree(int NewMaxDegree)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMaxDegree(NewMaxDegree);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetMaxSegments(int NewMaxSegments)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetMaxSegments(NewMaxSegments);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetForceApproxC1(bool ForceApproxC1)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetForceApproxC1(ForceApproxC1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTransitionMode(Macad::Occt::BRepBuilderAPI_TransitionMode Mode)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTransitionMode((::BRepBuilderAPI_TransitionMode)Mode);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::SetTransitionMode()
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->SetTransitionMode(BRepBuilderAPI_Transformed);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Simulate(int NumberOfSection, Macad::Occt::TopTools_ListOfShape^ Result)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Simulate(NumberOfSection, *(::TopTools_ListOfShape*)Result->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Result);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Build()
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepOffsetAPI_MakePipeShell::MakeSolid()
{
    bool _result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->MakeSolid();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakePipeShell::FirstShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->FirstShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_MakePipeShell::LastShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->LastShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakePipeShell::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

double Macad::Occt::BRepOffsetAPI_MakePipeShell::ErrorOnSurface()
{
    double _result = ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->ErrorOnSurface();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_MakePipeShell::Profiles(Macad::Occt::TopTools_ListOfShape^ theProfiles)
{
    ((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Profiles(*(::TopTools_ListOfShape*)theProfiles->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theProfiles);
}

Macad::Occt::TopoDS_Wire^ Macad::Occt::BRepOffsetAPI_MakePipeShell::Spine()
{
    ::TopoDS_Wire* _result = new ::TopoDS_Wire();
    *_result = (::TopoDS_Wire)((::BRepOffsetAPI_MakePipeShell*)_NativeInstance)->Spine();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Wire(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MakeThickSolid
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MakeThickSolid::BRepOffsetAPI_MakeThickSolid()
    : Macad::Occt::BRepOffsetAPI_MakeOffsetShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MakeThickSolid();
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidBySimple(Macad::Occt::TopoDS_Shape^ theS, double theOffsetValue)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidBySimple(*(::TopoDS_Shape*)theS->NativeInstance, theOffsetValue);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theS);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join, bool RemoveIntEdges, Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, RemoveIntEdges, *(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join, bool RemoveIntEdges)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, RemoveIntEdges, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter, Macad::Occt::GeomAbs_JoinType Join)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, (::GeomAbs_JoinType)Join, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection, bool SelfInter)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, SelfInter, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode, bool Intersection)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, Intersection, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol, Macad::Occt::BRepOffset_Mode Mode)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, (::BRepOffset_Mode)Mode, false, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::MakeThickSolidByJoin(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::TopTools_ListOfShape^ ClosingFaces, double Offset, double Tol)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->MakeThickSolidByJoin(*(::TopoDS_Shape*)S->NativeInstance, *(::TopTools_ListOfShape*)ClosingFaces->NativeInstance, Offset, Tol, BRepOffset_Skin, false, false, GeomAbs_Arc, false, ::Message_ProgressRange());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(ClosingFaces);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MakeThickSolid::Build()
{
    ((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_MakeThickSolid::Modified(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_MakeThickSolid*)_NativeInstance)->Modified(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_MiddlePath
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_MiddlePath::BRepOffsetAPI_MiddlePath(Macad::Occt::TopoDS_Shape^ aShape, Macad::Occt::TopoDS_Shape^ StartShape, Macad::Occt::TopoDS_Shape^ EndShape)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_MiddlePath(*(::TopoDS_Shape*)aShape->NativeInstance, *(::TopoDS_Shape*)StartShape->NativeInstance, *(::TopoDS_Shape*)EndShape->NativeInstance);
    System::GC::KeepAlive(aShape);
    System::GC::KeepAlive(StartShape);
    System::GC::KeepAlive(EndShape);
}

void Macad::Occt::BRepOffsetAPI_MiddlePath::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_MiddlePath*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_MiddlePath::Build()
{
    ((::BRepOffsetAPI_MiddlePath*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_NormalProjection
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_NormalProjection::BRepOffsetAPI_NormalProjection()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_NormalProjection();
}

Macad::Occt::BRepOffsetAPI_NormalProjection::BRepOffsetAPI_NormalProjection(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_NormalProjection(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Init(Macad::Occt::TopoDS_Shape^ S)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Init(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Add(Macad::Occt::TopoDS_Shape^ ToProj)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Add(*(::TopoDS_Shape*)ToProj->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(ToProj);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::SetParams(double Tol3D, double Tol2D, Macad::Occt::GeomAbs_Shape InternalContinuity, int MaxDegree, int MaxSeg)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->SetParams(Tol3D, Tol2D, (::GeomAbs_Shape)InternalContinuity, MaxDegree, MaxSeg);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::SetMaxDistance(double MaxDist)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->SetMaxDistance(MaxDist);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::SetLimit(bool FaceBoundaries)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->SetLimit(FaceBoundaries);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::SetLimit()
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->SetLimit(true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Compute3d(bool With3d)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Compute3d(With3d);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Compute3d()
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Compute3d(true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_NormalProjection::Build()
{
    ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepOffsetAPI_NormalProjection::IsDone()
{
    bool _result = ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_NormalProjection::Projection()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Projection();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_NormalProjection::Couple(Macad::Occt::TopoDS_Edge^ E)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Couple(*(::TopoDS_Edge*)E->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_NormalProjection::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_NormalProjection::Ancestor(Macad::Occt::TopoDS_Edge^ E)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->Ancestor(*(::TopoDS_Edge*)E->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_NormalProjection::BuildWire(Macad::Occt::TopTools_ListOfShape^ Liste)
{
    bool _result = ((::BRepOffsetAPI_NormalProjection*)_NativeInstance)->BuildWire(*(::TopTools_ListOfShape*)Liste->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Liste);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BRepOffsetAPI_ThruSections
//---------------------------------------------------------------------

Macad::Occt::BRepOffsetAPI_ThruSections::BRepOffsetAPI_ThruSections(bool isSolid, bool ruled, double pres3d)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_ThruSections(isSolid, ruled, pres3d);
}

Macad::Occt::BRepOffsetAPI_ThruSections::BRepOffsetAPI_ThruSections(bool isSolid, bool ruled)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_ThruSections(isSolid, ruled, 9.9999999999999995E-7);
}

Macad::Occt::BRepOffsetAPI_ThruSections::BRepOffsetAPI_ThruSections(bool isSolid)
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_ThruSections(isSolid, false, 9.9999999999999995E-7);
}

Macad::Occt::BRepOffsetAPI_ThruSections::BRepOffsetAPI_ThruSections()
    : Macad::Occt::BRepBuilderAPI_MakeShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepOffsetAPI_ThruSections(false, false, 9.9999999999999995E-7);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Init(bool isSolid, bool ruled, double pres3d)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Init(isSolid, ruled, pres3d);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Init(bool isSolid, bool ruled)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Init(isSolid, ruled, 9.9999999999999995E-7);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Init(bool isSolid)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Init(isSolid, false, 9.9999999999999995E-7);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Init()
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Init(false, false, 9.9999999999999995E-7);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::AddWire(Macad::Occt::TopoDS_Wire^ wire)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->AddWire(*(::TopoDS_Wire*)wire->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wire);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::AddVertex(Macad::Occt::TopoDS_Vertex^ aVertex)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->AddVertex(*(::TopoDS_Vertex*)aVertex->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aVertex);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::CheckCompatibility(bool check)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->CheckCompatibility(check);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::CheckCompatibility()
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->CheckCompatibility(true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::SetSmoothing(bool UseSmoothing)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->SetSmoothing(UseSmoothing);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::SetContinuity(Macad::Occt::GeomAbs_Shape C)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->SetContinuity((::GeomAbs_Shape)C);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::SetCriteriumWeight(double W1, double W2, double W3)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->SetCriteriumWeight(W1, W2, W3);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::SetMaxDegree(int MaxDeg)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->SetMaxDegree(MaxDeg);
    System::GC::KeepAlive(this);
}

Macad::Occt::GeomAbs_Shape Macad::Occt::BRepOffsetAPI_ThruSections::Continuity()
{
    ::GeomAbs_Shape _result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Continuity();
    auto _return = (Macad::Occt::GeomAbs_Shape)_result;
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::BRepOffsetAPI_ThruSections::MaxDegree()
{
    int _result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->MaxDegree();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepOffsetAPI_ThruSections::UseSmoothing()
{
    bool _result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->UseSmoothing();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepOffsetAPI_ThruSections::CriteriumWeight(double% W1, double% W2, double% W3)
{
    pin_ptr<double> pp_W1 = &W1;
    pin_ptr<double> pp_W2 = &W2;
    pin_ptr<double> pp_W3 = &W3;
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->CriteriumWeight(*(double*)pp_W1, *(double*)pp_W2, *(double*)pp_W3);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Build(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Build(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BRepOffsetAPI_ThruSections::Build()
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Build(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_ThruSections::FirstShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_ThruSections*)_NativeInstance)->FirstShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_ThruSections::LastShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepOffsetAPI_ThruSections*)_NativeInstance)->LastShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepOffsetAPI_ThruSections::GeneratedFace(Macad::Occt::TopoDS_Shape^ Edge)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->GeneratedFace(*(::TopoDS_Shape*)Edge->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Edge);
    return _return;
}

void Macad::Occt::BRepOffsetAPI_ThruSections::SetMutableInput(bool theIsMutableInput)
{
    ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->SetMutableInput(theIsMutableInput);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_ThruSections::Generated(Macad::Occt::TopoDS_Shape^ S)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Generated(*(::TopoDS_Shape*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BRepOffsetAPI_ThruSections::Wires()
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BRepOffsetAPI_ThruSections*)_NativeInstance)->Wires();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepOffsetAPI_ThruSections::IsMutableInput()
{
    bool _result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->IsMutableInput();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::BRepFill_ThruSectionErrorStatus Macad::Occt::BRepOffsetAPI_ThruSections::GetStatus()
{
    ::BRepFill_ThruSectionErrorStatus _result = ((::BRepOffsetAPI_ThruSections*)_NativeInstance)->GetStatus();
    auto _return = (Macad::Occt::BRepFill_ThruSectionErrorStatus)_result;
    System::GC::KeepAlive(this);
    return _return;
}


