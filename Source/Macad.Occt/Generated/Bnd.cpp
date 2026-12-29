// Generated wrapper code for package Bnd

#include "OcctPCH.h"
#include "Bnd.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "gp.h"
#include "TColStd.h"
#include "TColgp.h"


//---------------------------------------------------------------------
//  Class  Bnd_Array1OfBox
//---------------------------------------------------------------------

Macad::Occt::Bnd_Array1OfBox::Bnd_Array1OfBox()
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox();
}

Macad::Occt::Bnd_Array1OfBox::Bnd_Array1OfBox(int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox(theLower, theUpper);
}

Macad::Occt::Bnd_Array1OfBox::Bnd_Array1OfBox(Macad::Occt::Bnd_Box^ theBegin, int theLower, int theUpper, bool theUseBuffer)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox(*(::Bnd_Box*)theBegin->NativeInstance, theLower, theUpper, theUseBuffer);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_Array1OfBox::Bnd_Array1OfBox(Macad::Occt::Bnd_Box^ theBegin, int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox(*(::Bnd_Box*)theBegin->NativeInstance, theLower, theUpper, true);
    System::GC::KeepAlive(theBegin);
}

void Macad::Occt::Bnd_Array1OfBox::Init(Macad::Occt::Bnd_Box^ theValue)
{
    ((::Bnd_Array1OfBox*)_NativeInstance)->Init(*(::Bnd_Box*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_Array1OfBox::Size()
{
    int _result = ((::Bnd_Array1OfBox*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox::Length()
{
    int _result = ((::Bnd_Array1OfBox*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Array1OfBox::IsEmpty()
{
    bool _result = ((::Bnd_Array1OfBox*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox::Lower()
{
    int _result = ((::Bnd_Array1OfBox*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox::Upper()
{
    int _result = ((::Bnd_Array1OfBox*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Array1OfBox^ Macad::Occt::Bnd_Array1OfBox::Assign(Macad::Occt::Bnd_Array1OfBox^ theOther)
{
    ::Bnd_Array1OfBox* _result = new ::Bnd_Array1OfBox();
    *_result = ((::Bnd_Array1OfBox*)_NativeInstance)->Assign(*(::Bnd_Array1OfBox*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Array1OfBox^ Macad::Occt::Bnd_Array1OfBox::Move(Macad::Occt::Bnd_Array1OfBox^ theOther)
{
    ::Bnd_Array1OfBox* _result = new ::Bnd_Array1OfBox();
    *_result = ((::Bnd_Array1OfBox*)_NativeInstance)->Move(*(::Bnd_Array1OfBox*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::First()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_Array1OfBox*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::ChangeFirst()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_Array1OfBox*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::Last()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_Array1OfBox*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::ChangeLast()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_Array1OfBox*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::Value(int theIndex)
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_Array1OfBox*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Array1OfBox::ChangeValue(int theIndex)
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_Array1OfBox*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Array1OfBox::SetValue(int theIndex, Macad::Occt::Bnd_Box^ theItem)
{
    ((::Bnd_Array1OfBox*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Box*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_Array1OfBox::UpdateLowerBound(int theLower)
{
    ((::Bnd_Array1OfBox*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfBox::UpdateUpperBound(int theUpper)
{
    ((::Bnd_Array1OfBox*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfBox::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_Array1OfBox*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Array1OfBox::IsDeletable()
{
    bool _result = ((::Bnd_Array1OfBox*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Box^>^ Macad::Occt::Bnd_Array1OfBox::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_Array1OfBox::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_Array1OfBox::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_Array1OfBox2d
//---------------------------------------------------------------------

Macad::Occt::Bnd_Array1OfBox2d::Bnd_Array1OfBox2d()
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox2d();
}

Macad::Occt::Bnd_Array1OfBox2d::Bnd_Array1OfBox2d(int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox2d(theLower, theUpper);
}

Macad::Occt::Bnd_Array1OfBox2d::Bnd_Array1OfBox2d(Macad::Occt::Bnd_Box2d^ theBegin, int theLower, int theUpper, bool theUseBuffer)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox2d(*(::Bnd_Box2d*)theBegin->NativeInstance, theLower, theUpper, theUseBuffer);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_Array1OfBox2d::Bnd_Array1OfBox2d(Macad::Occt::Bnd_Box2d^ theBegin, int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfBox2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfBox2d(*(::Bnd_Box2d*)theBegin->NativeInstance, theLower, theUpper, true);
    System::GC::KeepAlive(theBegin);
}

void Macad::Occt::Bnd_Array1OfBox2d::Init(Macad::Occt::Bnd_Box2d^ theValue)
{
    ((::Bnd_Array1OfBox2d*)_NativeInstance)->Init(*(::Bnd_Box2d*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_Array1OfBox2d::Size()
{
    int _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox2d::Length()
{
    int _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Array1OfBox2d::IsEmpty()
{
    bool _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox2d::Lower()
{
    int _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfBox2d::Upper()
{
    int _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Array1OfBox2d^ Macad::Occt::Bnd_Array1OfBox2d::Assign(Macad::Occt::Bnd_Array1OfBox2d^ theOther)
{
    ::Bnd_Array1OfBox2d* _result = new ::Bnd_Array1OfBox2d();
    *_result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Assign(*(::Bnd_Array1OfBox2d*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox2d(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Array1OfBox2d^ Macad::Occt::Bnd_Array1OfBox2d::Move(Macad::Occt::Bnd_Array1OfBox2d^ theOther)
{
    ::Bnd_Array1OfBox2d* _result = new ::Bnd_Array1OfBox2d();
    *_result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->Move(*(::Bnd_Array1OfBox2d*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox2d(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::First()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_Array1OfBox2d*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::ChangeFirst()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::Last()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_Array1OfBox2d*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::ChangeLast()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::Value(int theIndex)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_Array1OfBox2d*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Array1OfBox2d::ChangeValue(int theIndex)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Array1OfBox2d::SetValue(int theIndex, Macad::Occt::Bnd_Box2d^ theItem)
{
    ((::Bnd_Array1OfBox2d*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Box2d*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_Array1OfBox2d::UpdateLowerBound(int theLower)
{
    ((::Bnd_Array1OfBox2d*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfBox2d::UpdateUpperBound(int theUpper)
{
    ((::Bnd_Array1OfBox2d*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfBox2d::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_Array1OfBox2d*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Array1OfBox2d::IsDeletable()
{
    bool _result = ((::Bnd_Array1OfBox2d*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Box2d^>^ Macad::Occt::Bnd_Array1OfBox2d::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box2d^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_Array1OfBox2d::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box2d^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_Array1OfBox2d::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_Array1OfSphere
//---------------------------------------------------------------------

Macad::Occt::Bnd_Array1OfSphere::Bnd_Array1OfSphere()
    : Macad::Occt::BaseClass<::Bnd_Array1OfSphere>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfSphere();
}

Macad::Occt::Bnd_Array1OfSphere::Bnd_Array1OfSphere(int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfSphere>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfSphere(theLower, theUpper);
}

Macad::Occt::Bnd_Array1OfSphere::Bnd_Array1OfSphere(Macad::Occt::Bnd_Sphere^ theBegin, int theLower, int theUpper, bool theUseBuffer)
    : Macad::Occt::BaseClass<::Bnd_Array1OfSphere>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfSphere(*(::Bnd_Sphere*)theBegin->NativeInstance, theLower, theUpper, theUseBuffer);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_Array1OfSphere::Bnd_Array1OfSphere(Macad::Occt::Bnd_Sphere^ theBegin, int theLower, int theUpper)
    : Macad::Occt::BaseClass<::Bnd_Array1OfSphere>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Array1OfSphere(*(::Bnd_Sphere*)theBegin->NativeInstance, theLower, theUpper, true);
    System::GC::KeepAlive(theBegin);
}

void Macad::Occt::Bnd_Array1OfSphere::Init(Macad::Occt::Bnd_Sphere^ theValue)
{
    ((::Bnd_Array1OfSphere*)_NativeInstance)->Init(*(::Bnd_Sphere*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_Array1OfSphere::Size()
{
    int _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfSphere::Length()
{
    int _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Array1OfSphere::IsEmpty()
{
    bool _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfSphere::Lower()
{
    int _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Array1OfSphere::Upper()
{
    int _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Array1OfSphere^ Macad::Occt::Bnd_Array1OfSphere::Assign(Macad::Occt::Bnd_Array1OfSphere^ theOther)
{
    ::Bnd_Array1OfSphere* _result = new ::Bnd_Array1OfSphere();
    *_result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Assign(*(::Bnd_Array1OfSphere*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfSphere(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Array1OfSphere^ Macad::Occt::Bnd_Array1OfSphere::Move(Macad::Occt::Bnd_Array1OfSphere^ theOther)
{
    ::Bnd_Array1OfSphere* _result = new ::Bnd_Array1OfSphere();
    *_result = ((::Bnd_Array1OfSphere*)_NativeInstance)->Move(*(::Bnd_Array1OfSphere*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfSphere(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::First()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_Array1OfSphere*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::ChangeFirst()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_Array1OfSphere*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::Last()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_Array1OfSphere*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::ChangeLast()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_Array1OfSphere*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::Value(int theIndex)
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_Array1OfSphere*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_Array1OfSphere::ChangeValue(int theIndex)
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_Array1OfSphere*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Array1OfSphere::SetValue(int theIndex, Macad::Occt::Bnd_Sphere^ theItem)
{
    ((::Bnd_Array1OfSphere*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Sphere*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_Array1OfSphere::UpdateLowerBound(int theLower)
{
    ((::Bnd_Array1OfSphere*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfSphere::UpdateUpperBound(int theUpper)
{
    ((::Bnd_Array1OfSphere*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Array1OfSphere::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_Array1OfSphere*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Array1OfSphere::IsDeletable()
{
    bool _result = ((::Bnd_Array1OfSphere*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Sphere^>^ Macad::Occt::Bnd_Array1OfSphere::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Sphere^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_Array1OfSphere::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Sphere^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_Array1OfSphere::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_Box
//---------------------------------------------------------------------

Macad::Occt::Bnd_Box::Bnd_Box()
    : Macad::Occt::BaseClass<::Bnd_Box>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Box();
}

Macad::Occt::Bnd_Box::Bnd_Box(Macad::Occt::Pnt theMin, Macad::Occt::Pnt theMax)
    : Macad::Occt::BaseClass<::Bnd_Box>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_theMin = &theMin;
    pin_ptr<Macad::Occt::Pnt> pp_theMax = &theMax;
    _NativeInstance = new ::Bnd_Box(*(gp_Pnt*)pp_theMin, *(gp_Pnt*)pp_theMax);
}

void Macad::Occt::Bnd_Box::SetWhole()
{
    ((::Bnd_Box*)_NativeInstance)->SetWhole();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::SetVoid()
{
    ((::Bnd_Box*)_NativeInstance)->SetVoid();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Set(Macad::Occt::Pnt P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::Bnd_Box*)_NativeInstance)->Set(*(gp_Pnt*)pp_P);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Set(Macad::Occt::Pnt P, Macad::Occt::Dir D)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::Bnd_Box*)_NativeInstance)->Set(*(gp_Pnt*)pp_P, *(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Update(double aXmin, double aYmin, double aZmin, double aXmax, double aYmax, double aZmax)
{
    ((::Bnd_Box*)_NativeInstance)->Update(aXmin, aYmin, aZmin, aXmax, aYmax, aZmax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Update(double X, double Y, double Z)
{
    ((::Bnd_Box*)_NativeInstance)->Update(X, Y, Z);
    System::GC::KeepAlive(this);
}

double Macad::Occt::Bnd_Box::GetGap()
{
    double _result = ((::Bnd_Box*)_NativeInstance)->GetGap();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Box::SetGap(double Tol)
{
    ((::Bnd_Box*)_NativeInstance)->SetGap(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Enlarge(double Tol)
{
    ((::Bnd_Box*)_NativeInstance)->Enlarge(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Get(double% theXmin, double% theYmin, double% theZmin, double% theXmax, double% theYmax, double% theZmax)
{
    pin_ptr<double> pp_theXmin = &theXmin;
    pin_ptr<double> pp_theYmin = &theYmin;
    pin_ptr<double> pp_theZmin = &theZmin;
    pin_ptr<double> pp_theXmax = &theXmax;
    pin_ptr<double> pp_theYmax = &theYmax;
    pin_ptr<double> pp_theZmax = &theZmax;
    ((::Bnd_Box*)_NativeInstance)->Get(*(double*)pp_theXmin, *(double*)pp_theYmin, *(double*)pp_theZmin, *(double*)pp_theXmax, *(double*)pp_theYmax, *(double*)pp_theZmax);
    System::GC::KeepAlive(this);
}

Macad::Occt::Pnt Macad::Occt::Bnd_Box::CornerMin()
{
    ::gp_Pnt _nativeResult = ((::Bnd_Box*)_NativeInstance)->CornerMin();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Pnt Macad::Occt::Bnd_Box::CornerMax()
{
    ::gp_Pnt _nativeResult = ((::Bnd_Box*)_NativeInstance)->CornerMax();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Box::OpenXmin()
{
    ((::Bnd_Box*)_NativeInstance)->OpenXmin();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::OpenXmax()
{
    ((::Bnd_Box*)_NativeInstance)->OpenXmax();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::OpenYmin()
{
    ((::Bnd_Box*)_NativeInstance)->OpenYmin();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::OpenYmax()
{
    ((::Bnd_Box*)_NativeInstance)->OpenYmax();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::OpenZmin()
{
    ((::Bnd_Box*)_NativeInstance)->OpenZmin();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::OpenZmax()
{
    ((::Bnd_Box*)_NativeInstance)->OpenZmax();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Box::IsOpen()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpen();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenXmin()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenXmin();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenXmax()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenXmax();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenYmin()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenYmin();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenYmax()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenYmax();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenZmin()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenZmin();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOpenZmax()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOpenZmax();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsWhole()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsWhole();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsVoid()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsXThin(double tol)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsXThin(tol);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsYThin(double tol)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsYThin(tol);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsZThin(double tol)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsZThin(tol);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsThin(double tol)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsThin(tol);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Box::Transformed(Macad::Occt::Trsf T)
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    pin_ptr<Macad::Occt::Trsf> pp_T = &T;
    *_result = ((::Bnd_Box*)_NativeInstance)->Transformed(*(gp_Trsf*)pp_T);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Box::Add(Macad::Occt::Bnd_Box^ Other)
{
    ((::Bnd_Box*)_NativeInstance)->Add(*(::Bnd_Box*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
}

void Macad::Occt::Bnd_Box::Add(Macad::Occt::Pnt P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::Bnd_Box*)_NativeInstance)->Add(*(gp_Pnt*)pp_P);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Add(Macad::Occt::Pnt P, Macad::Occt::Dir D)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::Bnd_Box*)_NativeInstance)->Add(*(gp_Pnt*)pp_P, *(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::Add(Macad::Occt::Dir D)
{
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::Bnd_Box*)_NativeInstance)->Add(*(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Pnt P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(gp_Pnt*)pp_P);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::gp_Lin^ L)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(::gp_Lin*)L->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Pln P)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(gp_Pln*)pp_P);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Bnd_Box^ Other)
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(::Bnd_Box*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Bnd_Box^ Other, Macad::Occt::Trsf T)
{
    pin_ptr<Macad::Occt::Trsf> pp_T = &T;
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(::Bnd_Box*)Other->NativeInstance, *(gp_Trsf*)pp_T);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Trsf T1, Macad::Occt::Bnd_Box^ Other, Macad::Occt::Trsf T2)
{
    pin_ptr<Macad::Occt::Trsf> pp_T1 = &T1;
    pin_ptr<Macad::Occt::Trsf> pp_T2 = &T2;
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(gp_Trsf*)pp_T1, *(::Bnd_Box*)Other->NativeInstance, *(gp_Trsf*)pp_T2);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

bool Macad::Occt::Bnd_Box::IsOut(Macad::Occt::Pnt P1, Macad::Occt::Pnt P2, Macad::Occt::Dir D)
{
    pin_ptr<Macad::Occt::Pnt> pp_P1 = &P1;
    pin_ptr<Macad::Occt::Pnt> pp_P2 = &P2;
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    bool _result = ((::Bnd_Box*)_NativeInstance)->IsOut(*(gp_Pnt*)pp_P1, *(gp_Pnt*)pp_P2, *(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_Box::Distance(Macad::Occt::Bnd_Box^ Other)
{
    double _result = ((::Bnd_Box*)_NativeInstance)->Distance(*(::Bnd_Box*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

void Macad::Occt::Bnd_Box::Dump()
{
    ((::Bnd_Box*)_NativeInstance)->Dump();
    System::GC::KeepAlive(this);
}

double Macad::Occt::Bnd_Box::SquareExtent()
{
    double _result = ((::Bnd_Box*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_Box::FinitePart()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_Box*)_NativeInstance)->FinitePart();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Bnd_Box::HasFinitePart()
{
    bool _result = ((::Bnd_Box*)_NativeInstance)->HasFinitePart();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Box::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_Box*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_Box*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_Box2d
//---------------------------------------------------------------------

Macad::Occt::Bnd_Box2d::Bnd_Box2d()
    : Macad::Occt::BaseClass<::Bnd_Box2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Box2d();
}

void Macad::Occt::Bnd_Box2d::SetWhole()
{
    ((::Bnd_Box2d*)_NativeInstance)->SetWhole();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::SetVoid()
{
    ((::Bnd_Box2d*)_NativeInstance)->SetVoid();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Set(Macad::Occt::Pnt2d thePnt)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    ((::Bnd_Box2d*)_NativeInstance)->Set(*(gp_Pnt2d*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Set(Macad::Occt::Pnt2d thePnt, Macad::Occt::Dir2d theDir)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    pin_ptr<Macad::Occt::Dir2d> pp_theDir = &theDir;
    ((::Bnd_Box2d*)_NativeInstance)->Set(*(gp_Pnt2d*)pp_thePnt, *(gp_Dir2d*)pp_theDir);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Update(double aXmin, double aYmin, double aXmax, double aYmax)
{
    ((::Bnd_Box2d*)_NativeInstance)->Update(aXmin, aYmin, aXmax, aYmax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Update(double X, double Y)
{
    ((::Bnd_Box2d*)_NativeInstance)->Update(X, Y);
    System::GC::KeepAlive(this);
}

double Macad::Occt::Bnd_Box2d::GetGap()
{
    double _result = ((::Bnd_Box2d*)_NativeInstance)->GetGap();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Box2d::SetGap(double Tol)
{
    ((::Bnd_Box2d*)_NativeInstance)->SetGap(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Enlarge(double theTol)
{
    ((::Bnd_Box2d*)_NativeInstance)->Enlarge(theTol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Get(double% aXmin, double% aYmin, double% aXmax, double% aYmax)
{
    pin_ptr<double> pp_aXmin = &aXmin;
    pin_ptr<double> pp_aYmin = &aYmin;
    pin_ptr<double> pp_aXmax = &aXmax;
    pin_ptr<double> pp_aYmax = &aYmax;
    ((::Bnd_Box2d*)_NativeInstance)->Get(*(double*)pp_aXmin, *(double*)pp_aYmin, *(double*)pp_aXmax, *(double*)pp_aYmax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::OpenXmin()
{
    ((::Bnd_Box2d*)_NativeInstance)->OpenXmin();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::OpenXmax()
{
    ((::Bnd_Box2d*)_NativeInstance)->OpenXmax();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::OpenYmin()
{
    ((::Bnd_Box2d*)_NativeInstance)->OpenYmin();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::OpenYmax()
{
    ((::Bnd_Box2d*)_NativeInstance)->OpenYmax();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Box2d::IsOpenXmin()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOpenXmin();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOpenXmax()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOpenXmax();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOpenYmin()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOpenYmin();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOpenYmax()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOpenYmax();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsWhole()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsWhole();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsVoid()
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_Box2d::Transformed(Macad::Occt::Trsf2d T)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    pin_ptr<Macad::Occt::Trsf2d> pp_T = &T;
    *_result = ((::Bnd_Box2d*)_NativeInstance)->Transformed(*(gp_Trsf2d*)pp_T);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Box2d::Add(Macad::Occt::Bnd_Box2d^ Other)
{
    ((::Bnd_Box2d*)_NativeInstance)->Add(*(::Bnd_Box2d*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
}

void Macad::Occt::Bnd_Box2d::Add(Macad::Occt::Pnt2d thePnt)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    ((::Bnd_Box2d*)_NativeInstance)->Add(*(gp_Pnt2d*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Add(Macad::Occt::Pnt2d thePnt, Macad::Occt::Dir2d theDir)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    pin_ptr<Macad::Occt::Dir2d> pp_theDir = &theDir;
    ((::Bnd_Box2d*)_NativeInstance)->Add(*(gp_Pnt2d*)pp_thePnt, *(gp_Dir2d*)pp_theDir);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Box2d::Add(Macad::Occt::Dir2d D)
{
    pin_ptr<Macad::Occt::Dir2d> pp_D = &D;
    ((::Bnd_Box2d*)_NativeInstance)->Add(*(gp_Dir2d*)pp_D);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::Pnt2d P)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_P = &P;
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(gp_Pnt2d*)pp_P);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::gp_Lin2d^ theL)
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(::gp_Lin2d*)theL->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theL);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::Pnt2d theP0, Macad::Occt::Pnt2d theP1)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_theP0 = &theP0;
    pin_ptr<Macad::Occt::Pnt2d> pp_theP1 = &theP1;
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(gp_Pnt2d*)pp_theP0, *(gp_Pnt2d*)pp_theP1);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::Bnd_Box2d^ Other)
{
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(::Bnd_Box2d*)Other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::Bnd_Box2d^ theOther, Macad::Occt::Trsf2d theTrsf)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(::Bnd_Box2d*)theOther->NativeInstance, *(gp_Trsf2d*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::Bnd_Box2d::IsOut(Macad::Occt::Trsf2d T1, Macad::Occt::Bnd_Box2d^ Other, Macad::Occt::Trsf2d T2)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_T1 = &T1;
    pin_ptr<Macad::Occt::Trsf2d> pp_T2 = &T2;
    bool _result = ((::Bnd_Box2d*)_NativeInstance)->IsOut(*(gp_Trsf2d*)pp_T1, *(::Bnd_Box2d*)Other->NativeInstance, *(gp_Trsf2d*)pp_T2);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Other);
    return _result;
}

void Macad::Occt::Bnd_Box2d::Dump()
{
    ((::Bnd_Box2d*)_NativeInstance)->Dump();
    System::GC::KeepAlive(this);
}

double Macad::Occt::Bnd_Box2d::SquareExtent()
{
    double _result = ((::Bnd_Box2d*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  Bnd_Sphere
//---------------------------------------------------------------------

Macad::Occt::Bnd_Sphere::Bnd_Sphere()
    : Macad::Occt::BaseClass<::Bnd_Sphere>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Sphere();
}

Macad::Occt::Bnd_Sphere::Bnd_Sphere(Macad::Occt::XYZ theCntr, double theRad, int theU, int theV)
    : Macad::Occt::BaseClass<::Bnd_Sphere>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCntr = &theCntr;
    _NativeInstance = new ::Bnd_Sphere(*(gp_XYZ*)pp_theCntr, theRad, theU, theV);
}

int Macad::Occt::Bnd_Sphere::U()
{
    int _result = ((::Bnd_Sphere*)_NativeInstance)->U();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Sphere::V()
{
    int _result = ((::Bnd_Sphere*)_NativeInstance)->V();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Sphere::IsValid()
{
    bool _result = ((::Bnd_Sphere*)_NativeInstance)->IsValid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Sphere::SetValid(bool isValid)
{
    ((::Bnd_Sphere*)_NativeInstance)->SetValid(isValid);
    System::GC::KeepAlive(this);
}

Macad::Occt::XYZ Macad::Occt::Bnd_Sphere::Center()
{
    ::gp_XYZ _nativeResult = ((::Bnd_Sphere*)_NativeInstance)->Center();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_Sphere::Radius()
{
    double _result = ((::Bnd_Sphere*)_NativeInstance)->Radius();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Sphere::Distances(Macad::Occt::XYZ theXYZ, double% theMin, double% theMax)
{
    pin_ptr<Macad::Occt::XYZ> pp_theXYZ = &theXYZ;
    pin_ptr<double> pp_theMin = &theMin;
    pin_ptr<double> pp_theMax = &theMax;
    ((::Bnd_Sphere*)_NativeInstance)->Distances(*(gp_XYZ*)pp_theXYZ, *(double*)pp_theMin, *(double*)pp_theMax);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Sphere::SquareDistances(Macad::Occt::XYZ theXYZ, double% theMin, double% theMax)
{
    pin_ptr<Macad::Occt::XYZ> pp_theXYZ = &theXYZ;
    pin_ptr<double> pp_theMin = &theMin;
    pin_ptr<double> pp_theMax = &theMax;
    ((::Bnd_Sphere*)_NativeInstance)->SquareDistances(*(gp_XYZ*)pp_theXYZ, *(double*)pp_theMin, *(double*)pp_theMax);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Sphere::Project(Macad::Occt::XYZ theNode, Macad::Occt::XYZ% theProjNode, double% theDist, bool% theInside)
{
    pin_ptr<Macad::Occt::XYZ> pp_theNode = &theNode;
    pin_ptr<Macad::Occt::XYZ> pp_theProjNode = &theProjNode;
    pin_ptr<double> pp_theDist = &theDist;
    pin_ptr<bool> pp_theInside = &theInside;
    bool _result = ((::Bnd_Sphere*)_NativeInstance)->Project(*(gp_XYZ*)pp_theNode, *(gp_XYZ*)pp_theProjNode, *(double*)pp_theDist, *(bool*)pp_theInside);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_Sphere::Distance(Macad::Occt::XYZ theNode)
{
    pin_ptr<Macad::Occt::XYZ> pp_theNode = &theNode;
    double _result = ((::Bnd_Sphere*)_NativeInstance)->Distance(*(gp_XYZ*)pp_theNode);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_Sphere::SquareDistance(Macad::Occt::XYZ theNode)
{
    pin_ptr<Macad::Occt::XYZ> pp_theNode = &theNode;
    double _result = ((::Bnd_Sphere*)_NativeInstance)->SquareDistance(*(gp_XYZ*)pp_theNode);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Sphere::Add(Macad::Occt::Bnd_Sphere^ theOther)
{
    ((::Bnd_Sphere*)_NativeInstance)->Add(*(::Bnd_Sphere*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

bool Macad::Occt::Bnd_Sphere::IsOut(Macad::Occt::Bnd_Sphere^ theOther)
{
    bool _result = ((::Bnd_Sphere*)_NativeInstance)->IsOut(*(::Bnd_Sphere*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::Bnd_Sphere::IsOut(Macad::Occt::XYZ thePnt, double% theMaxDist)
{
    pin_ptr<Macad::Occt::XYZ> pp_thePnt = &thePnt;
    pin_ptr<double> pp_theMaxDist = &theMaxDist;
    bool _result = ((::Bnd_Sphere*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_thePnt, *(double*)pp_theMaxDist);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_Sphere::SquareExtent()
{
    double _result = ((::Bnd_Sphere*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  Bnd_B2d
//---------------------------------------------------------------------

Macad::Occt::Bnd_B2d::Bnd_B2d()
    : Macad::Occt::BaseClass<::Bnd_B2d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_B2d();
}

Macad::Occt::Bnd_B2d::Bnd_B2d(Macad::Occt::XY theCenter, Macad::Occt::XY theHSize)
    : Macad::Occt::BaseClass<::Bnd_B2d>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    pin_ptr<Macad::Occt::XY> pp_theHSize = &theHSize;
    _NativeInstance = new ::Bnd_B2d(*(gp_XY*)pp_theCenter, *(gp_XY*)pp_theHSize);
}

bool Macad::Occt::Bnd_B2d::IsVoid()
{
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B2d::Clear()
{
    ((::Bnd_B2d*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2d::Add(Macad::Occt::XY thePnt)
{
    pin_ptr<Macad::Occt::XY> pp_thePnt = &thePnt;
    ((::Bnd_B2d*)_NativeInstance)->Add(*(gp_XY*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2d::Add(Macad::Occt::Pnt2d thePnt)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    ((::Bnd_B2d*)_NativeInstance)->Add(*(gp_Pnt2d*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2d::Add(Macad::Occt::Bnd_B2d^ theBox)
{
    ((::Bnd_B2d*)_NativeInstance)->Add(*(::Bnd_B2d*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

Macad::Occt::XY Macad::Occt::Bnd_B2d::CornerMin()
{
    ::gp_XY _nativeResult = ((::Bnd_B2d*)_NativeInstance)->CornerMin();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XY Macad::Occt::Bnd_B2d::CornerMax()
{
    ::gp_XY _nativeResult = ((::Bnd_B2d*)_NativeInstance)->CornerMax();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_B2d::SquareExtent()
{
    double _result = ((::Bnd_B2d*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B2d::Enlarge(double theDiff)
{
    ((::Bnd_B2d*)_NativeInstance)->Enlarge(theDiff);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_B2d::Limit(Macad::Occt::Bnd_B2d^ theOtherBox)
{
    bool _result = ((::Bnd_B2d*)_NativeInstance)->Limit(*(::Bnd_B2d*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

Macad::Occt::Bnd_B2d^ Macad::Occt::Bnd_B2d::Transformed(Macad::Occt::Trsf2d theTrsf)
{
    ::Bnd_B2d* _result = new ::Bnd_B2d();
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    *_result = ((::Bnd_B2d*)_NativeInstance)->Transformed(*(gp_Trsf2d*)pp_theTrsf);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_B2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::XY thePnt)
{
    pin_ptr<Macad::Occt::XY> pp_thePnt = &thePnt;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(gp_XY*)pp_thePnt);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::XY theCenter, double theRadius, bool isCircleHollow)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(gp_XY*)pp_theCenter, theRadius, isCircleHollow);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::XY theCenter, double theRadius)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(gp_XY*)pp_theCenter, theRadius, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::Bnd_B2d^ theOtherBox)
{
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(::Bnd_B2d*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::Bnd_B2d^ theOtherBox, Macad::Occt::Trsf2d theTrsf)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(::Bnd_B2d*)theOtherBox->NativeInstance, *(gp_Trsf2d*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::Ax2d theLine)
{
    pin_ptr<Macad::Occt::Ax2d> pp_theLine = &theLine;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(gp_Ax2d*)pp_theLine);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsOut(Macad::Occt::XY theP0, Macad::Occt::XY theP1)
{
    pin_ptr<Macad::Occt::XY> pp_theP0 = &theP0;
    pin_ptr<Macad::Occt::XY> pp_theP1 = &theP1;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsOut(*(gp_XY*)pp_theP0, *(gp_XY*)pp_theP1);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsIn(Macad::Occt::Bnd_B2d^ theBox)
{
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsIn(*(::Bnd_B2d*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::Bnd_B2d::IsIn(Macad::Occt::Bnd_B2d^ theBox, Macad::Occt::Trsf2d theTrsf)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B2d*)_NativeInstance)->IsIn(*(::Bnd_B2d*)theBox->NativeInstance, *(gp_Trsf2d*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

void Macad::Occt::Bnd_B2d::SetCenter(Macad::Occt::XY theCenter)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    ((::Bnd_B2d*)_NativeInstance)->SetCenter(*(gp_XY*)pp_theCenter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2d::SetHSize(Macad::Occt::XY theHSize)
{
    pin_ptr<Macad::Occt::XY> pp_theHSize = &theHSize;
    ((::Bnd_B2d*)_NativeInstance)->SetHSize(*(gp_XY*)pp_theHSize);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_B2f
//---------------------------------------------------------------------

Macad::Occt::Bnd_B2f::Bnd_B2f()
    : Macad::Occt::BaseClass<::Bnd_B2f>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_B2f();
}

Macad::Occt::Bnd_B2f::Bnd_B2f(Macad::Occt::XY theCenter, Macad::Occt::XY theHSize)
    : Macad::Occt::BaseClass<::Bnd_B2f>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    pin_ptr<Macad::Occt::XY> pp_theHSize = &theHSize;
    _NativeInstance = new ::Bnd_B2f(*(gp_XY*)pp_theCenter, *(gp_XY*)pp_theHSize);
}

bool Macad::Occt::Bnd_B2f::IsVoid()
{
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B2f::Clear()
{
    ((::Bnd_B2f*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2f::Add(Macad::Occt::XY thePnt)
{
    pin_ptr<Macad::Occt::XY> pp_thePnt = &thePnt;
    ((::Bnd_B2f*)_NativeInstance)->Add(*(gp_XY*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2f::Add(Macad::Occt::Pnt2d thePnt)
{
    pin_ptr<Macad::Occt::Pnt2d> pp_thePnt = &thePnt;
    ((::Bnd_B2f*)_NativeInstance)->Add(*(gp_Pnt2d*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2f::Add(Macad::Occt::Bnd_B2f^ theBox)
{
    ((::Bnd_B2f*)_NativeInstance)->Add(*(::Bnd_B2f*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

Macad::Occt::XY Macad::Occt::Bnd_B2f::CornerMin()
{
    ::gp_XY _nativeResult = ((::Bnd_B2f*)_NativeInstance)->CornerMin();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XY Macad::Occt::Bnd_B2f::CornerMax()
{
    ::gp_XY _nativeResult = ((::Bnd_B2f*)_NativeInstance)->CornerMax();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_B2f::SquareExtent()
{
    double _result = ((::Bnd_B2f*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B2f::Enlarge(double theDiff)
{
    ((::Bnd_B2f*)_NativeInstance)->Enlarge(theDiff);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_B2f::Limit(Macad::Occt::Bnd_B2f^ theOtherBox)
{
    bool _result = ((::Bnd_B2f*)_NativeInstance)->Limit(*(::Bnd_B2f*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

Macad::Occt::Bnd_B2f^ Macad::Occt::Bnd_B2f::Transformed(Macad::Occt::Trsf2d theTrsf)
{
    ::Bnd_B2f* _result = new ::Bnd_B2f();
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    *_result = ((::Bnd_B2f*)_NativeInstance)->Transformed(*(gp_Trsf2d*)pp_theTrsf);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_B2f(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::XY thePnt)
{
    pin_ptr<Macad::Occt::XY> pp_thePnt = &thePnt;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(gp_XY*)pp_thePnt);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::XY theCenter, double theRadius, bool isCircleHollow)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(gp_XY*)pp_theCenter, theRadius, isCircleHollow);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::XY theCenter, double theRadius)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(gp_XY*)pp_theCenter, theRadius, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::Bnd_B2f^ theOtherBox)
{
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(::Bnd_B2f*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::Bnd_B2f^ theOtherBox, Macad::Occt::Trsf2d theTrsf)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(::Bnd_B2f*)theOtherBox->NativeInstance, *(gp_Trsf2d*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::Ax2d theLine)
{
    pin_ptr<Macad::Occt::Ax2d> pp_theLine = &theLine;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(gp_Ax2d*)pp_theLine);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsOut(Macad::Occt::XY theP0, Macad::Occt::XY theP1)
{
    pin_ptr<Macad::Occt::XY> pp_theP0 = &theP0;
    pin_ptr<Macad::Occt::XY> pp_theP1 = &theP1;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsOut(*(gp_XY*)pp_theP0, *(gp_XY*)pp_theP1);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsIn(Macad::Occt::Bnd_B2f^ theBox)
{
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsIn(*(::Bnd_B2f*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::Bnd_B2f::IsIn(Macad::Occt::Bnd_B2f^ theBox, Macad::Occt::Trsf2d theTrsf)
{
    pin_ptr<Macad::Occt::Trsf2d> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B2f*)_NativeInstance)->IsIn(*(::Bnd_B2f*)theBox->NativeInstance, *(gp_Trsf2d*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

void Macad::Occt::Bnd_B2f::SetCenter(Macad::Occt::XY theCenter)
{
    pin_ptr<Macad::Occt::XY> pp_theCenter = &theCenter;
    ((::Bnd_B2f*)_NativeInstance)->SetCenter(*(gp_XY*)pp_theCenter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B2f::SetHSize(Macad::Occt::XY theHSize)
{
    pin_ptr<Macad::Occt::XY> pp_theHSize = &theHSize;
    ((::Bnd_B2f*)_NativeInstance)->SetHSize(*(gp_XY*)pp_theHSize);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_B3d
//---------------------------------------------------------------------

Macad::Occt::Bnd_B3d::Bnd_B3d()
    : Macad::Occt::BaseClass<::Bnd_B3d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_B3d();
}

Macad::Occt::Bnd_B3d::Bnd_B3d(Macad::Occt::XYZ theCenter, Macad::Occt::XYZ theHSize)
    : Macad::Occt::BaseClass<::Bnd_B3d>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    pin_ptr<Macad::Occt::XYZ> pp_theHSize = &theHSize;
    _NativeInstance = new ::Bnd_B3d(*(gp_XYZ*)pp_theCenter, *(gp_XYZ*)pp_theHSize);
}

bool Macad::Occt::Bnd_B3d::IsVoid()
{
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B3d::Clear()
{
    ((::Bnd_B3d*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3d::Add(Macad::Occt::XYZ thePnt)
{
    pin_ptr<Macad::Occt::XYZ> pp_thePnt = &thePnt;
    ((::Bnd_B3d*)_NativeInstance)->Add(*(gp_XYZ*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3d::Add(Macad::Occt::Pnt thePnt)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePnt = &thePnt;
    ((::Bnd_B3d*)_NativeInstance)->Add(*(gp_Pnt*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3d::Add(Macad::Occt::Bnd_B3d^ theBox)
{
    ((::Bnd_B3d*)_NativeInstance)->Add(*(::Bnd_B3d*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

Macad::Occt::XYZ Macad::Occt::Bnd_B3d::CornerMin()
{
    ::gp_XYZ _nativeResult = ((::Bnd_B3d*)_NativeInstance)->CornerMin();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_B3d::CornerMax()
{
    ::gp_XYZ _nativeResult = ((::Bnd_B3d*)_NativeInstance)->CornerMax();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_B3d::SquareExtent()
{
    double _result = ((::Bnd_B3d*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B3d::Enlarge(double theDiff)
{
    ((::Bnd_B3d*)_NativeInstance)->Enlarge(theDiff);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_B3d::Limit(Macad::Occt::Bnd_B3d^ theOtherBox)
{
    bool _result = ((::Bnd_B3d*)_NativeInstance)->Limit(*(::Bnd_B3d*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

Macad::Occt::Bnd_B3d^ Macad::Occt::Bnd_B3d::Transformed(Macad::Occt::Trsf theTrsf)
{
    ::Bnd_B3d* _result = new ::Bnd_B3d();
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    *_result = ((::Bnd_B3d*)_NativeInstance)->Transformed(*(gp_Trsf*)pp_theTrsf);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_B3d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::XYZ thePnt)
{
    pin_ptr<Macad::Occt::XYZ> pp_thePnt = &thePnt;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_thePnt);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::XYZ theCenter, double theRadius, bool isSphereHollow)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_theCenter, theRadius, isSphereHollow);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::XYZ theCenter, double theRadius)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_theCenter, theRadius, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Bnd_B3d^ theOtherBox)
{
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(::Bnd_B3d*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Bnd_B3d^ theOtherBox, Macad::Occt::Trsf theTrsf)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(::Bnd_B3d*)theOtherBox->NativeInstance, *(gp_Trsf*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Ax1 theLine, bool isRay, double theOverthickness)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, isRay, theOverthickness);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Ax1 theLine, bool isRay)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, isRay, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Ax1 theLine)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, false, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsOut(Macad::Occt::Ax3 thePlane)
{
    pin_ptr<Macad::Occt::Ax3> pp_thePlane = &thePlane;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsOut(*(gp_Ax3*)pp_thePlane);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsIn(Macad::Occt::Bnd_B3d^ theBox)
{
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsIn(*(::Bnd_B3d*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::Bnd_B3d::IsIn(Macad::Occt::Bnd_B3d^ theBox, Macad::Occt::Trsf theTrsf)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B3d*)_NativeInstance)->IsIn(*(::Bnd_B3d*)theBox->NativeInstance, *(gp_Trsf*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

void Macad::Occt::Bnd_B3d::SetCenter(Macad::Occt::XYZ theCenter)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    ((::Bnd_B3d*)_NativeInstance)->SetCenter(*(gp_XYZ*)pp_theCenter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3d::SetHSize(Macad::Occt::XYZ theHSize)
{
    pin_ptr<Macad::Occt::XYZ> pp_theHSize = &theHSize;
    ((::Bnd_B3d*)_NativeInstance)->SetHSize(*(gp_XYZ*)pp_theHSize);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_B3f
//---------------------------------------------------------------------

Macad::Occt::Bnd_B3f::Bnd_B3f()
    : Macad::Occt::BaseClass<::Bnd_B3f>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_B3f();
}

Macad::Occt::Bnd_B3f::Bnd_B3f(Macad::Occt::XYZ theCenter, Macad::Occt::XYZ theHSize)
    : Macad::Occt::BaseClass<::Bnd_B3f>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    pin_ptr<Macad::Occt::XYZ> pp_theHSize = &theHSize;
    _NativeInstance = new ::Bnd_B3f(*(gp_XYZ*)pp_theCenter, *(gp_XYZ*)pp_theHSize);
}

bool Macad::Occt::Bnd_B3f::IsVoid()
{
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B3f::Clear()
{
    ((::Bnd_B3f*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3f::Add(Macad::Occt::XYZ thePnt)
{
    pin_ptr<Macad::Occt::XYZ> pp_thePnt = &thePnt;
    ((::Bnd_B3f*)_NativeInstance)->Add(*(gp_XYZ*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3f::Add(Macad::Occt::Pnt thePnt)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePnt = &thePnt;
    ((::Bnd_B3f*)_NativeInstance)->Add(*(gp_Pnt*)pp_thePnt);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3f::Add(Macad::Occt::Bnd_B3f^ theBox)
{
    ((::Bnd_B3f*)_NativeInstance)->Add(*(::Bnd_B3f*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

Macad::Occt::XYZ Macad::Occt::Bnd_B3f::CornerMin()
{
    ::gp_XYZ _nativeResult = ((::Bnd_B3f*)_NativeInstance)->CornerMin();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_B3f::CornerMax()
{
    ::gp_XYZ _nativeResult = ((::Bnd_B3f*)_NativeInstance)->CornerMax();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_B3f::SquareExtent()
{
    double _result = ((::Bnd_B3f*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_B3f::Enlarge(double theDiff)
{
    ((::Bnd_B3f*)_NativeInstance)->Enlarge(theDiff);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_B3f::Limit(Macad::Occt::Bnd_B3f^ theOtherBox)
{
    bool _result = ((::Bnd_B3f*)_NativeInstance)->Limit(*(::Bnd_B3f*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

Macad::Occt::Bnd_B3f^ Macad::Occt::Bnd_B3f::Transformed(Macad::Occt::Trsf theTrsf)
{
    ::Bnd_B3f* _result = new ::Bnd_B3f();
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    *_result = ((::Bnd_B3f*)_NativeInstance)->Transformed(*(gp_Trsf*)pp_theTrsf);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_B3f(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::XYZ thePnt)
{
    pin_ptr<Macad::Occt::XYZ> pp_thePnt = &thePnt;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_thePnt);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::XYZ theCenter, double theRadius, bool isSphereHollow)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_theCenter, theRadius, isSphereHollow);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::XYZ theCenter, double theRadius)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_XYZ*)pp_theCenter, theRadius, false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Bnd_B3f^ theOtherBox)
{
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(::Bnd_B3f*)theOtherBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Bnd_B3f^ theOtherBox, Macad::Occt::Trsf theTrsf)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(::Bnd_B3f*)theOtherBox->NativeInstance, *(gp_Trsf*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOtherBox);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Ax1 theLine, bool isRay, double theOverthickness)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, isRay, theOverthickness);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Ax1 theLine, bool isRay)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, isRay, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Ax1 theLine)
{
    pin_ptr<Macad::Occt::Ax1> pp_theLine = &theLine;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_Ax1*)pp_theLine, false, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsOut(Macad::Occt::Ax3 thePlane)
{
    pin_ptr<Macad::Occt::Ax3> pp_thePlane = &thePlane;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsOut(*(gp_Ax3*)pp_thePlane);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsIn(Macad::Occt::Bnd_B3f^ theBox)
{
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsIn(*(::Bnd_B3f*)theBox->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::Bnd_B3f::IsIn(Macad::Occt::Bnd_B3f^ theBox, Macad::Occt::Trsf theTrsf)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    bool _result = ((::Bnd_B3f*)_NativeInstance)->IsIn(*(::Bnd_B3f*)theBox->NativeInstance, *(gp_Trsf*)pp_theTrsf);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _result;
}

void Macad::Occt::Bnd_B3f::SetCenter(Macad::Occt::XYZ theCenter)
{
    pin_ptr<Macad::Occt::XYZ> pp_theCenter = &theCenter;
    ((::Bnd_B3f*)_NativeInstance)->SetCenter(*(gp_XYZ*)pp_theCenter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_B3f::SetHSize(Macad::Occt::XYZ theHSize)
{
    pin_ptr<Macad::Occt::XYZ> pp_theHSize = &theHSize;
    ((::Bnd_B3f*)_NativeInstance)->SetHSize(*(gp_XYZ*)pp_theHSize);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfBox
//---------------------------------------------------------------------

Macad::Occt::Bnd_HArray1OfBox::Bnd_HArray1OfBox()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox();
}

Macad::Occt::Bnd_HArray1OfBox::Bnd_HArray1OfBox(int theLower, int theUpper)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox(theLower, theUpper);
}

Macad::Occt::Bnd_HArray1OfBox::Bnd_HArray1OfBox(int theLower, int theUpper, Macad::Occt::Bnd_Box^ theValue)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox(theLower, theUpper, *(::Bnd_Box*)theValue->NativeInstance);
    System::GC::KeepAlive(theValue);
}

Macad::Occt::Bnd_HArray1OfBox::Bnd_HArray1OfBox(Macad::Occt::Bnd_Box^ theBegin, int theLower, int theUpper, bool parameter1)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox(*(::Bnd_Box*)theBegin->NativeInstance, theLower, theUpper, parameter1);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_HArray1OfBox::Bnd_HArray1OfBox(Macad::Occt::Bnd_Array1OfBox^ theOther)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox(*(::Bnd_Array1OfBox*)theOther->NativeInstance);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::Bnd_Array1OfBox^ Macad::Occt::Bnd_HArray1OfBox::Array1()
{
    ::Bnd_Array1OfBox* _result = new ::Bnd_Array1OfBox();
    *_result = (::Bnd_Array1OfBox)((::Bnd_HArray1OfBox*)_NativeInstance)->Array1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Array1OfBox^ Macad::Occt::Bnd_HArray1OfBox::ChangeArray1()
{
    ::Bnd_Array1OfBox* _result = new ::Bnd_Array1OfBox();
    *_result = ((::Bnd_HArray1OfBox*)_NativeInstance)->ChangeArray1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfBox::Init(Macad::Occt::Bnd_Box^ theValue)
{
    ((::Bnd_HArray1OfBox*)_NativeInstance)->Init(*(::Bnd_Box*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_HArray1OfBox::Size()
{
    int _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox::Length()
{
    int _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_HArray1OfBox::IsEmpty()
{
    bool _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox::Lower()
{
    int _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox::Upper()
{
    int _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfBox^ Macad::Occt::Bnd_HArray1OfBox::Assign(Macad::Occt::Bnd_HArray1OfBox^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_HArray1OfBox^ Macad::Occt::Bnd_HArray1OfBox::Move(Macad::Occt::Bnd_HArray1OfBox^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::First()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_HArray1OfBox*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::ChangeFirst()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_HArray1OfBox*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::Last()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_HArray1OfBox*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::ChangeLast()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_HArray1OfBox*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::Value(int theIndex)
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::Bnd_HArray1OfBox*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box^ Macad::Occt::Bnd_HArray1OfBox::ChangeValue(int theIndex)
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = ((::Bnd_HArray1OfBox*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfBox::SetValue(int theIndex, Macad::Occt::Bnd_Box^ theItem)
{
    ((::Bnd_HArray1OfBox*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Box*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_HArray1OfBox::UpdateLowerBound(int theLower)
{
    ((::Bnd_HArray1OfBox*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfBox::UpdateUpperBound(int theUpper)
{
    ((::Bnd_HArray1OfBox*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfBox::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_HArray1OfBox*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_HArray1OfBox::IsDeletable()
{
    bool _result = ((::Bnd_HArray1OfBox*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfBox^ Macad::Occt::Bnd_HArray1OfBox::CreateDowncasted(::Bnd_HArray1OfBox* instance)
{
    return gcnew Macad::Occt::Bnd_HArray1OfBox( instance );
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Box^>^ Macad::Occt::Bnd_HArray1OfBox::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_HArray1OfBox::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfBox::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_BoundSortBox
//---------------------------------------------------------------------

Macad::Occt::Bnd_BoundSortBox::Bnd_BoundSortBox()
    : Macad::Occt::BaseClass<::Bnd_BoundSortBox>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_BoundSortBox();
}

void Macad::Occt::Bnd_BoundSortBox::Initialize(Macad::Occt::Bnd_Box^ CompleteBox, Macad::Occt::Bnd_HArray1OfBox^ SetOfBox)
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Initialize(*(::Bnd_Box*)CompleteBox->NativeInstance, Handle(::Bnd_HArray1OfBox)(SetOfBox->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(CompleteBox);
    System::GC::KeepAlive(SetOfBox);
}

void Macad::Occt::Bnd_BoundSortBox::Initialize(Macad::Occt::Bnd_HArray1OfBox^ SetOfBox)
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Initialize(Handle(::Bnd_HArray1OfBox)(SetOfBox->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SetOfBox);
}

void Macad::Occt::Bnd_BoundSortBox::Initialize(Macad::Occt::Bnd_Box^ CompleteBox, int nbComponents)
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Initialize(*(::Bnd_Box*)CompleteBox->NativeInstance, nbComponents);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(CompleteBox);
}

void Macad::Occt::Bnd_BoundSortBox::Add(Macad::Occt::Bnd_Box^ theBox, int boxIndex)
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Add(*(::Bnd_Box*)theBox->NativeInstance, boxIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

Macad::Occt::TColStd_ListOfInteger^ Macad::Occt::Bnd_BoundSortBox::Compare(Macad::Occt::Bnd_Box^ theBox)
{
    ::TColStd_ListOfInteger* _result = new ::TColStd_ListOfInteger();
    *_result = (::TColStd_ListOfInteger)((::Bnd_BoundSortBox*)_NativeInstance)->Compare(*(::Bnd_Box*)theBox->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_ListOfInteger(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
    return _return;
}

Macad::Occt::TColStd_ListOfInteger^ Macad::Occt::Bnd_BoundSortBox::Compare(Macad::Occt::Pln P)
{
    ::TColStd_ListOfInteger* _result = new ::TColStd_ListOfInteger();
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    *_result = (::TColStd_ListOfInteger)((::Bnd_BoundSortBox*)_NativeInstance)->Compare(*(gp_Pln*)pp_P);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TColStd_ListOfInteger(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_BoundSortBox::Dump()
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Dump();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_BoundSortBox::Destroy()
{
    ((::Bnd_BoundSortBox*)_NativeInstance)->Destroy();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfBox2d
//---------------------------------------------------------------------

Macad::Occt::Bnd_HArray1OfBox2d::Bnd_HArray1OfBox2d()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox2d();
}

Macad::Occt::Bnd_HArray1OfBox2d::Bnd_HArray1OfBox2d(int theLower, int theUpper)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox2d(theLower, theUpper);
}

Macad::Occt::Bnd_HArray1OfBox2d::Bnd_HArray1OfBox2d(int theLower, int theUpper, Macad::Occt::Bnd_Box2d^ theValue)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox2d(theLower, theUpper, *(::Bnd_Box2d*)theValue->NativeInstance);
    System::GC::KeepAlive(theValue);
}

Macad::Occt::Bnd_HArray1OfBox2d::Bnd_HArray1OfBox2d(Macad::Occt::Bnd_Box2d^ theBegin, int theLower, int theUpper, bool parameter1)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox2d(*(::Bnd_Box2d*)theBegin->NativeInstance, theLower, theUpper, parameter1);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_HArray1OfBox2d::Bnd_HArray1OfBox2d(Macad::Occt::Bnd_Array1OfBox2d^ theOther)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfBox2d(*(::Bnd_Array1OfBox2d*)theOther->NativeInstance);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::Bnd_Array1OfBox2d^ Macad::Occt::Bnd_HArray1OfBox2d::Array1()
{
    ::Bnd_Array1OfBox2d* _result = new ::Bnd_Array1OfBox2d();
    *_result = (::Bnd_Array1OfBox2d)((::Bnd_HArray1OfBox2d*)_NativeInstance)->Array1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Array1OfBox2d^ Macad::Occt::Bnd_HArray1OfBox2d::ChangeArray1()
{
    ::Bnd_Array1OfBox2d* _result = new ::Bnd_Array1OfBox2d();
    *_result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->ChangeArray1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfBox2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfBox2d::Init(Macad::Occt::Bnd_Box2d^ theValue)
{
    ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Init(*(::Bnd_Box2d*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_HArray1OfBox2d::Size()
{
    int _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox2d::Length()
{
    int _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_HArray1OfBox2d::IsEmpty()
{
    bool _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox2d::Lower()
{
    int _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfBox2d::Upper()
{
    int _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfBox2d^ Macad::Occt::Bnd_HArray1OfBox2d::Assign(Macad::Occt::Bnd_HArray1OfBox2d^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_HArray1OfBox2d^ Macad::Occt::Bnd_HArray1OfBox2d::Move(Macad::Occt::Bnd_HArray1OfBox2d^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::First()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_HArray1OfBox2d*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::ChangeFirst()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::Last()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_HArray1OfBox2d*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::ChangeLast()
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::Value(int theIndex)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = (::Bnd_Box2d)((::Bnd_HArray1OfBox2d*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Box2d^ Macad::Occt::Bnd_HArray1OfBox2d::ChangeValue(int theIndex)
{
    ::Bnd_Box2d* _result = new ::Bnd_Box2d();
    *_result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box2d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfBox2d::SetValue(int theIndex, Macad::Occt::Bnd_Box2d^ theItem)
{
    ((::Bnd_HArray1OfBox2d*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Box2d*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_HArray1OfBox2d::UpdateLowerBound(int theLower)
{
    ((::Bnd_HArray1OfBox2d*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfBox2d::UpdateUpperBound(int theUpper)
{
    ((::Bnd_HArray1OfBox2d*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfBox2d::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_HArray1OfBox2d*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_HArray1OfBox2d::IsDeletable()
{
    bool _result = ((::Bnd_HArray1OfBox2d*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfBox2d^ Macad::Occt::Bnd_HArray1OfBox2d::CreateDowncasted(::Bnd_HArray1OfBox2d* instance)
{
    return gcnew Macad::Occt::Bnd_HArray1OfBox2d( instance );
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Box2d^>^ Macad::Occt::Bnd_HArray1OfBox2d::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box2d^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_HArray1OfBox2d::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Box2d^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfBox2d::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfSphere
//---------------------------------------------------------------------

Macad::Occt::Bnd_HArray1OfSphere::Bnd_HArray1OfSphere()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfSphere();
}

Macad::Occt::Bnd_HArray1OfSphere::Bnd_HArray1OfSphere(int theLower, int theUpper)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfSphere(theLower, theUpper);
}

Macad::Occt::Bnd_HArray1OfSphere::Bnd_HArray1OfSphere(int theLower, int theUpper, Macad::Occt::Bnd_Sphere^ theValue)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfSphere(theLower, theUpper, *(::Bnd_Sphere*)theValue->NativeInstance);
    System::GC::KeepAlive(theValue);
}

Macad::Occt::Bnd_HArray1OfSphere::Bnd_HArray1OfSphere(Macad::Occt::Bnd_Sphere^ theBegin, int theLower, int theUpper, bool parameter1)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfSphere(*(::Bnd_Sphere*)theBegin->NativeInstance, theLower, theUpper, parameter1);
    System::GC::KeepAlive(theBegin);
}

Macad::Occt::Bnd_HArray1OfSphere::Bnd_HArray1OfSphere(Macad::Occt::Bnd_Array1OfSphere^ theOther)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::Bnd_HArray1OfSphere(*(::Bnd_Array1OfSphere*)theOther->NativeInstance);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::Bnd_Array1OfSphere^ Macad::Occt::Bnd_HArray1OfSphere::Array1()
{
    ::Bnd_Array1OfSphere* _result = new ::Bnd_Array1OfSphere();
    *_result = (::Bnd_Array1OfSphere)((::Bnd_HArray1OfSphere*)_NativeInstance)->Array1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfSphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Array1OfSphere^ Macad::Occt::Bnd_HArray1OfSphere::ChangeArray1()
{
    ::Bnd_Array1OfSphere* _result = new ::Bnd_Array1OfSphere();
    *_result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->ChangeArray1();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Array1OfSphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfSphere::Init(Macad::Occt::Bnd_Sphere^ theValue)
{
    ((::Bnd_HArray1OfSphere*)_NativeInstance)->Init(*(::Bnd_Sphere*)theValue->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theValue);
}

int Macad::Occt::Bnd_HArray1OfSphere::Size()
{
    int _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfSphere::Length()
{
    int _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_HArray1OfSphere::IsEmpty()
{
    bool _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfSphere::Lower()
{
    int _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_HArray1OfSphere::Upper()
{
    int _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfSphere^ Macad::Occt::Bnd_HArray1OfSphere::Assign(Macad::Occt::Bnd_HArray1OfSphere^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_HArray1OfSphere^ Macad::Occt::Bnd_HArray1OfSphere::Move(Macad::Occt::Bnd_HArray1OfSphere^ theOther)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::First()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_HArray1OfSphere*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::ChangeFirst()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::Last()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_HArray1OfSphere*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::ChangeLast()
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::Value(int theIndex)
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = (::Bnd_Sphere)((::Bnd_HArray1OfSphere*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Bnd_Sphere^ Macad::Occt::Bnd_HArray1OfSphere::ChangeValue(int theIndex)
{
    ::Bnd_Sphere* _result = new ::Bnd_Sphere();
    *_result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Sphere(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_HArray1OfSphere::SetValue(int theIndex, Macad::Occt::Bnd_Sphere^ theItem)
{
    ((::Bnd_HArray1OfSphere*)_NativeInstance)->SetValue(theIndex, *(::Bnd_Sphere*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Bnd_HArray1OfSphere::UpdateLowerBound(int theLower)
{
    ((::Bnd_HArray1OfSphere*)_NativeInstance)->UpdateLowerBound(theLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfSphere::UpdateUpperBound(int theUpper)
{
    ((::Bnd_HArray1OfSphere*)_NativeInstance)->UpdateUpperBound(theUpper);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_HArray1OfSphere::Resize(int theLower, int theUpper, bool theToCopyData)
{
    ((::Bnd_HArray1OfSphere*)_NativeInstance)->Resize(theLower, theUpper, theToCopyData);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_HArray1OfSphere::IsDeletable()
{
    bool _result = ((::Bnd_HArray1OfSphere*)_NativeInstance)->IsDeletable();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Bnd_HArray1OfSphere^ Macad::Occt::Bnd_HArray1OfSphere::CreateDowncasted(::Bnd_HArray1OfSphere* instance)
{
    return gcnew Macad::Occt::Bnd_HArray1OfSphere( instance );
}

System::Collections::Generic::IEnumerator<Macad::Occt::Bnd_Sphere^>^ Macad::Occt::Bnd_HArray1OfSphere::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Sphere^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Bnd_HArray1OfSphere::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Bnd_Sphere^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Bnd_HArray1OfSphere::Iterator
//---------------------------------------------------------------------



//---------------------------------------------------------------------
//  Class  Bnd_OBB
//---------------------------------------------------------------------

Macad::Occt::Bnd_OBB::Bnd_OBB()
    : Macad::Occt::BaseClass<::Bnd_OBB>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_OBB();
}

Macad::Occt::Bnd_OBB::Bnd_OBB(Macad::Occt::Pnt theCenter, Macad::Occt::Dir theXDirection, Macad::Occt::Dir theYDirection, Macad::Occt::Dir theZDirection, double theHXSize, double theHYSize, double theHZSize)
    : Macad::Occt::BaseClass<::Bnd_OBB>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_theCenter = &theCenter;
    pin_ptr<Macad::Occt::Dir> pp_theXDirection = &theXDirection;
    pin_ptr<Macad::Occt::Dir> pp_theYDirection = &theYDirection;
    pin_ptr<Macad::Occt::Dir> pp_theZDirection = &theZDirection;
    _NativeInstance = new ::Bnd_OBB(*(gp_Pnt*)pp_theCenter, *(gp_Dir*)pp_theXDirection, *(gp_Dir*)pp_theYDirection, *(gp_Dir*)pp_theZDirection, theHXSize, theHYSize, theHZSize);
}

Macad::Occt::Bnd_OBB::Bnd_OBB(Macad::Occt::Bnd_Box^ theBox)
    : Macad::Occt::BaseClass<::Bnd_OBB>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_OBB(*(::Bnd_Box*)theBox->NativeInstance);
    System::GC::KeepAlive(theBox);
}

void Macad::Occt::Bnd_OBB::ReBuild(Macad::Occt::TColgp_Array1OfPnt^ theListOfPoints, Macad::Occt::TColStd_Array1OfReal^ theListOfTolerances, bool theIsOptimal)
{
    ((::Bnd_OBB*)_NativeInstance)->ReBuild(*(::TColgp_Array1OfPnt*)theListOfPoints->NativeInstance, (::TColStd_Array1OfReal*)theListOfTolerances->NativeInstance, theIsOptimal);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theListOfPoints);
    System::GC::KeepAlive(theListOfTolerances);
}

void Macad::Occt::Bnd_OBB::ReBuild(Macad::Occt::TColgp_Array1OfPnt^ theListOfPoints, Macad::Occt::TColStd_Array1OfReal^ theListOfTolerances)
{
    ((::Bnd_OBB*)_NativeInstance)->ReBuild(*(::TColgp_Array1OfPnt*)theListOfPoints->NativeInstance, (::TColStd_Array1OfReal*)theListOfTolerances->NativeInstance, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theListOfPoints);
    System::GC::KeepAlive(theListOfTolerances);
}

void Macad::Occt::Bnd_OBB::ReBuild(Macad::Occt::TColgp_Array1OfPnt^ theListOfPoints)
{
    ((::Bnd_OBB*)_NativeInstance)->ReBuild(*(::TColgp_Array1OfPnt*)theListOfPoints->NativeInstance, nullptr, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theListOfPoints);
}

void Macad::Occt::Bnd_OBB::SetCenter(Macad::Occt::Pnt theCenter)
{
    pin_ptr<Macad::Occt::Pnt> pp_theCenter = &theCenter;
    ((::Bnd_OBB*)_NativeInstance)->SetCenter(*(gp_Pnt*)pp_theCenter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::SetXComponent(Macad::Occt::Dir theXDirection, double theHXSize)
{
    pin_ptr<Macad::Occt::Dir> pp_theXDirection = &theXDirection;
    ((::Bnd_OBB*)_NativeInstance)->SetXComponent(*(gp_Dir*)pp_theXDirection, theHXSize);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::SetYComponent(Macad::Occt::Dir theYDirection, double theHYSize)
{
    pin_ptr<Macad::Occt::Dir> pp_theYDirection = &theYDirection;
    ((::Bnd_OBB*)_NativeInstance)->SetYComponent(*(gp_Dir*)pp_theYDirection, theHYSize);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::SetZComponent(Macad::Occt::Dir theZDirection, double theHZSize)
{
    pin_ptr<Macad::Occt::Dir> pp_theZDirection = &theZDirection;
    ((::Bnd_OBB*)_NativeInstance)->SetZComponent(*(gp_Dir*)pp_theZDirection, theHZSize);
    System::GC::KeepAlive(this);
}

Macad::Occt::Ax3 Macad::Occt::Bnd_OBB::Position()
{
    ::gp_Ax3 _nativeResult = ((::Bnd_OBB*)_NativeInstance)->Position();
    auto _return = Macad::Occt::Ax3(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_OBB::Center()
{
    ::gp_XYZ _nativeResult = ((::Bnd_OBB*)_NativeInstance)->Center();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_OBB::XDirection()
{
    ::gp_XYZ _nativeResult = ((::Bnd_OBB*)_NativeInstance)->XDirection();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_OBB::YDirection()
{
    ::gp_XYZ _nativeResult = ((::Bnd_OBB*)_NativeInstance)->YDirection();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XYZ Macad::Occt::Bnd_OBB::ZDirection()
{
    ::gp_XYZ _nativeResult = ((::Bnd_OBB*)_NativeInstance)->ZDirection();
    auto _return = Macad::Occt::XYZ(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::Bnd_OBB::XHSize()
{
    double _result = ((::Bnd_OBB*)_NativeInstance)->XHSize();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_OBB::YHSize()
{
    double _result = ((::Bnd_OBB*)_NativeInstance)->YHSize();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_OBB::ZHSize()
{
    double _result = ((::Bnd_OBB*)_NativeInstance)->ZHSize();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_OBB::IsVoid()
{
    bool _result = ((::Bnd_OBB*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_OBB::SetVoid()
{
    ((::Bnd_OBB*)_NativeInstance)->SetVoid();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::SetAABox(bool theFlag)
{
    pin_ptr<bool> pp_theFlag = &theFlag;
    ((::Bnd_OBB*)_NativeInstance)->SetAABox(*(bool*)pp_theFlag);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_OBB::IsAABox()
{
    bool _result = ((::Bnd_OBB*)_NativeInstance)->IsAABox();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_OBB::Enlarge(double theGapAdd)
{
    ((::Bnd_OBB*)_NativeInstance)->Enlarge(theGapAdd);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_OBB::GetVertex(Macad::Occt::Pnt theP)
{
    pin_ptr<Macad::Occt::Pnt> pp_theP = &theP;
    bool _result = ((::Bnd_OBB*)_NativeInstance)->GetVertex((gp_Pnt*)pp_theP);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_OBB::SquareExtent()
{
    double _result = ((::Bnd_OBB*)_NativeInstance)->SquareExtent();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_OBB::IsOut(Macad::Occt::Bnd_OBB^ theOther)
{
    bool _result = ((::Bnd_OBB*)_NativeInstance)->IsOut(*(::Bnd_OBB*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::Bnd_OBB::IsOut(Macad::Occt::Pnt theP)
{
    pin_ptr<Macad::Occt::Pnt> pp_theP = &theP;
    bool _result = ((::Bnd_OBB*)_NativeInstance)->IsOut(*(gp_Pnt*)pp_theP);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_OBB::IsCompletelyInside(Macad::Occt::Bnd_OBB^ theOther)
{
    bool _result = ((::Bnd_OBB*)_NativeInstance)->IsCompletelyInside(*(::Bnd_OBB*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

void Macad::Occt::Bnd_OBB::Add(Macad::Occt::Bnd_OBB^ theOther)
{
    ((::Bnd_OBB*)_NativeInstance)->Add(*(::Bnd_OBB*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

void Macad::Occt::Bnd_OBB::Add(Macad::Occt::Pnt theP)
{
    pin_ptr<Macad::Occt::Pnt> pp_theP = &theP;
    ((::Bnd_OBB*)_NativeInstance)->Add(*(gp_Pnt*)pp_theP);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_OBB*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_OBB::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_OBB*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_Range
//---------------------------------------------------------------------

Macad::Occt::Bnd_Range::Bnd_Range()
    : Macad::Occt::BaseClass<::Bnd_Range>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Range();
}

Macad::Occt::Bnd_Range::Bnd_Range(double theMin, double theMax)
    : Macad::Occt::BaseClass<::Bnd_Range>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Range(theMin, theMax);
}

void Macad::Occt::Bnd_Range::Common(Macad::Occt::Bnd_Range^ theOther)
{
    ((::Bnd_Range*)_NativeInstance)->Common(*(::Bnd_Range*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

bool Macad::Occt::Bnd_Range::Union(Macad::Occt::Bnd_Range^ theOther)
{
    bool _result = ((::Bnd_Range*)_NativeInstance)->Union(*(::Bnd_Range*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

int Macad::Occt::Bnd_Range::IsIntersected(double theVal, double thePeriod)
{
    int _result = ((::Bnd_Range*)_NativeInstance)->IsIntersected(theVal, thePeriod);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Bnd_Range::IsIntersected(double theVal)
{
    int _result = ((::Bnd_Range*)_NativeInstance)->IsIntersected(theVal, 0.);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Range::Add(double theParameter)
{
    ((::Bnd_Range*)_NativeInstance)->Add(theParameter);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Range::Add(Macad::Occt::Bnd_Range^ theRange)
{
    ((::Bnd_Range*)_NativeInstance)->Add(*(::Bnd_Range*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

bool Macad::Occt::Bnd_Range::GetMin(double% thePar)
{
    pin_ptr<double> pp_thePar = &thePar;
    bool _result = ((::Bnd_Range*)_NativeInstance)->GetMin(*(double*)pp_thePar);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Range::GetMax(double% thePar)
{
    pin_ptr<double> pp_thePar = &thePar;
    bool _result = ((::Bnd_Range*)_NativeInstance)->GetMax(*(double*)pp_thePar);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Range::GetBounds(double% theFirstPar, double% theLastPar)
{
    pin_ptr<double> pp_theFirstPar = &theFirstPar;
    pin_ptr<double> pp_theLastPar = &theLastPar;
    bool _result = ((::Bnd_Range*)_NativeInstance)->GetBounds(*(double*)pp_theFirstPar, *(double*)pp_theLastPar);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Range::GetIntermediatePoint(double theLambda, double% theParameter)
{
    pin_ptr<double> pp_theParameter = &theParameter;
    bool _result = ((::Bnd_Range*)_NativeInstance)->GetIntermediatePoint(theLambda, *(double*)pp_theParameter);
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Bnd_Range::Delta()
{
    double _result = ((::Bnd_Range*)_NativeInstance)->Delta();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Range::IsVoid()
{
    bool _result = ((::Bnd_Range*)_NativeInstance)->IsVoid();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Bnd_Range::SetVoid()
{
    ((::Bnd_Range*)_NativeInstance)->SetVoid();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Range::Enlarge(double theDelta)
{
    ((::Bnd_Range*)_NativeInstance)->Enlarge(theDelta);
    System::GC::KeepAlive(this);
}

Macad::Occt::Bnd_Range^ Macad::Occt::Bnd_Range::Shifted(double theVal)
{
    ::Bnd_Range* _result = new ::Bnd_Range();
    *_result = ((::Bnd_Range*)_NativeInstance)->Shifted(theVal);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Range(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Bnd_Range::Shift(double theVal)
{
    ((::Bnd_Range*)_NativeInstance)->Shift(theVal);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Range::TrimFrom(double theValLower)
{
    ((::Bnd_Range*)_NativeInstance)->TrimFrom(theValLower);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Range::TrimTo(double theValUpper)
{
    ((::Bnd_Range*)_NativeInstance)->TrimTo(theValUpper);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::Bnd_Range::IsOut(double theValue)
{
    bool _result = ((::Bnd_Range*)_NativeInstance)->IsOut(theValue);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Bnd_Range::IsOut(Macad::Occt::Bnd_Range^ theRange)
{
    bool _result = ((::Bnd_Range*)_NativeInstance)->IsOut(*(::Bnd_Range*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
    return _result;
}

void Macad::Occt::Bnd_Range::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_Range*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::Bnd_Range::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::Bnd_Range*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Bnd_Tools
//---------------------------------------------------------------------

Macad::Occt::Bnd_Tools::Bnd_Tools()
    : Macad::Occt::BaseClass<::Bnd_Tools>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Bnd_Tools();
}


