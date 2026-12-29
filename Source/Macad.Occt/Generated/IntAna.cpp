// Generated wrapper code for package IntAna

#include "OcctPCH.h"
#include "IntAna.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "gp.h"
#include "TColStd.h"


//---------------------------------------------------------------------
//  Class  IntAna_ListOfCurve
//---------------------------------------------------------------------

Macad::Occt::IntAna_ListOfCurve::IntAna_ListOfCurve()
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_ListOfCurve();
}

Macad::Occt::IntAna_ListOfCurve::IntAna_ListOfCurve(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_ListOfCurve(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::IntAna_ListOfCurve::Size()
{
    int _result = ((::IntAna_ListOfCurve*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::IntAna_ListOfCurve^ Macad::Occt::IntAna_ListOfCurve::Assign(Macad::Occt::IntAna_ListOfCurve^ theOther)
{
    ::IntAna_ListOfCurve* _result = new ::IntAna_ListOfCurve();
    *_result = ((::IntAna_ListOfCurve*)_NativeInstance)->Assign(*(::IntAna_ListOfCurve*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_ListOfCurve(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::IntAna_ListOfCurve::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::IntAna_ListOfCurve*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::IntAna_ListOfCurve::Clear()
{
    ((::IntAna_ListOfCurve*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::First()
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = (::IntAna_Curve)((::IntAna_ListOfCurve*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::Last()
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = (::IntAna_Curve)((::IntAna_ListOfCurve*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::Append(Macad::Occt::IntAna_Curve^ theItem)
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = ((::IntAna_ListOfCurve*)_NativeInstance)->Append(*(::IntAna_Curve*)theItem->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::Prepend(Macad::Occt::IntAna_Curve^ theItem)
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = ((::IntAna_ListOfCurve*)_NativeInstance)->Prepend(*(::IntAna_Curve*)theItem->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

void Macad::Occt::IntAna_ListOfCurve::RemoveFirst()
{
    ((::IntAna_ListOfCurve*)_NativeInstance)->RemoveFirst();
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_ListOfCurve::Remove(Macad::Occt::IntAna_ListOfCurve::Iterator^ theIter)
{
    ((::IntAna_ListOfCurve*)_NativeInstance)->Remove(*(::IntAna_ListOfCurve::Iterator*)theIter->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theIter);
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::InsertBefore(Macad::Occt::IntAna_Curve^ theItem, Macad::Occt::IntAna_ListOfCurve::Iterator^ theIter)
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = ((::IntAna_ListOfCurve*)_NativeInstance)->InsertBefore(*(::IntAna_Curve*)theItem->NativeInstance, *(::IntAna_ListOfCurve::Iterator*)theIter->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::InsertAfter(Macad::Occt::IntAna_Curve^ theItem, Macad::Occt::IntAna_ListOfCurve::Iterator^ theIter)
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = ((::IntAna_ListOfCurve*)_NativeInstance)->InsertAfter(*(::IntAna_Curve*)theItem->NativeInstance, *(::IntAna_ListOfCurve::Iterator*)theIter->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

void Macad::Occt::IntAna_ListOfCurve::Reverse()
{
    ((::IntAna_ListOfCurve*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}

System::Collections::Generic::IEnumerator<Macad::Occt::IntAna_Curve^>^ Macad::Occt::IntAna_ListOfCurve::GetEnumerator()
{
    auto _iterator = gcnew Macad::Occt::IntAna_ListOfCurve::Iterator(new ::IntAna_ListOfCurve::Iterator(*NativeInstance));
    _iterator->SetCollection(this);
    return _iterator;
}

System::Collections::IEnumerator^ Macad::Occt::IntAna_ListOfCurve::GetEnumerator2()
{
    auto _iterator = gcnew Macad::Occt::IntAna_ListOfCurve::Iterator(new ::IntAna_ListOfCurve::Iterator(*NativeInstance));
    _iterator->SetCollection(this);
    return _iterator;
}



//---------------------------------------------------------------------
//  Class  IntAna_ListOfCurve::Iterator
//---------------------------------------------------------------------

Macad::Occt::IntAna_ListOfCurve::Iterator::Iterator()
    : Macad::Occt::IteratorEnumerator<Macad::Occt::IntAna_Curve^, ::IntAna_ListOfCurve::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_ListOfCurve::Iterator();
}

bool Macad::Occt::IntAna_ListOfCurve::Iterator::More()
{
    bool _result = ((::IntAna_ListOfCurve::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::IntAna_ListOfCurve::Iterator::Next()
{
    ((::IntAna_ListOfCurve::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::Iterator::Value()
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = (::IntAna_Curve)((::IntAna_ListOfCurve::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_ListOfCurve::Iterator::ChangeValue()
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = ((::IntAna_ListOfCurve::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  IntAna_Curve
//---------------------------------------------------------------------

Macad::Occt::IntAna_Curve::IntAna_Curve()
    : Macad::Occt::BaseClass<::IntAna_Curve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Curve();
}

void Macad::Occt::IntAna_Curve::SetCylinderQuadValues(Macad::Occt::gp_Cylinder^ Cylinder, double Qxx, double Qyy, double Qzz, double Qxy, double Qxz, double Qyz, double Qx, double Qy, double Qz, double Q1, double Tol, double DomInf, double DomSup, bool TwoZForATheta, bool ZIsPositive)
{
    ((::IntAna_Curve*)_NativeInstance)->SetCylinderQuadValues(*(::gp_Cylinder*)Cylinder->NativeInstance, Qxx, Qyy, Qzz, Qxy, Qxz, Qyz, Qx, Qy, Qz, Q1, Tol, DomInf, DomSup, TwoZForATheta, ZIsPositive);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cylinder);
}

void Macad::Occt::IntAna_Curve::SetConeQuadValues(Macad::Occt::gp_Cone^ Cone, double Qxx, double Qyy, double Qzz, double Qxy, double Qxz, double Qyz, double Qx, double Qy, double Qz, double Q1, double Tol, double DomInf, double DomSup, bool TwoZForATheta, bool ZIsPositive)
{
    ((::IntAna_Curve*)_NativeInstance)->SetConeQuadValues(*(::gp_Cone*)Cone->NativeInstance, Qxx, Qyy, Qzz, Qxy, Qxz, Qyz, Qx, Qy, Qz, Q1, Tol, DomInf, DomSup, TwoZForATheta, ZIsPositive);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cone);
}

bool Macad::Occt::IntAna_Curve::IsOpen()
{
    bool _result = ((::IntAna_Curve*)_NativeInstance)->IsOpen();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::IntAna_Curve::Domain(double% theFirst, double% theLast)
{
    pin_ptr<double> pp_theFirst = &theFirst;
    pin_ptr<double> pp_theLast = &theLast;
    ((::IntAna_Curve*)_NativeInstance)->Domain(*(double*)pp_theFirst, *(double*)pp_theLast);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::IntAna_Curve::IsConstant()
{
    bool _result = ((::IntAna_Curve*)_NativeInstance)->IsConstant();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_Curve::IsFirstOpen()
{
    bool _result = ((::IntAna_Curve*)_NativeInstance)->IsFirstOpen();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_Curve::IsLastOpen()
{
    bool _result = ((::IntAna_Curve*)_NativeInstance)->IsLastOpen();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_Curve::Value(double Theta)
{
    ::gp_Pnt _nativeResult = ((::IntAna_Curve*)_NativeInstance)->Value(Theta);
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::IntAna_Curve::D1u(double Theta, Macad::Occt::Pnt% P, Macad::Occt::Vec% V)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_V = &V;
    bool _result = ((::IntAna_Curve*)_NativeInstance)->D1u(Theta, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_V);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::IntAna_Curve::FindParameter(Macad::Occt::Pnt P, Macad::Occt::TColStd_ListOfReal^ theParams)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::IntAna_Curve*)_NativeInstance)->FindParameter(*(gp_Pnt*)pp_P, *(::TColStd_ListOfReal*)theParams->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParams);
}

void Macad::Occt::IntAna_Curve::SetIsFirstOpen(bool Flag)
{
    ((::IntAna_Curve*)_NativeInstance)->SetIsFirstOpen(Flag);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_Curve::SetIsLastOpen(bool Flag)
{
    ((::IntAna_Curve*)_NativeInstance)->SetIsLastOpen(Flag);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_Curve::SetDomain(double theFirst, double theLast)
{
    ((::IntAna_Curve*)_NativeInstance)->SetDomain(theFirst, theLast);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  IntAna_Int3Pln
//---------------------------------------------------------------------

Macad::Occt::IntAna_Int3Pln::IntAna_Int3Pln()
    : Macad::Occt::BaseClass<::IntAna_Int3Pln>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Int3Pln();
}

Macad::Occt::IntAna_Int3Pln::IntAna_Int3Pln(Macad::Occt::Pln P1, Macad::Occt::Pln P2, Macad::Occt::Pln P3)
    : Macad::Occt::BaseClass<::IntAna_Int3Pln>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P1 = &P1;
    pin_ptr<Macad::Occt::Pln> pp_P2 = &P2;
    pin_ptr<Macad::Occt::Pln> pp_P3 = &P3;
    _NativeInstance = new ::IntAna_Int3Pln(*(gp_Pln*)pp_P1, *(gp_Pln*)pp_P2, *(gp_Pln*)pp_P3);
}

void Macad::Occt::IntAna_Int3Pln::Perform(Macad::Occt::Pln P1, Macad::Occt::Pln P2, Macad::Occt::Pln P3)
{
    pin_ptr<Macad::Occt::Pln> pp_P1 = &P1;
    pin_ptr<Macad::Occt::Pln> pp_P2 = &P2;
    pin_ptr<Macad::Occt::Pln> pp_P3 = &P3;
    ((::IntAna_Int3Pln*)_NativeInstance)->Perform(*(gp_Pln*)pp_P1, *(gp_Pln*)pp_P2, *(gp_Pln*)pp_P3);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::IntAna_Int3Pln::IsDone()
{
    bool _result = ((::IntAna_Int3Pln*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_Int3Pln::IsEmpty()
{
    bool _result = ((::IntAna_Int3Pln*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_Int3Pln::Value()
{
    ::gp_Pnt _nativeResult = ((::IntAna_Int3Pln*)_NativeInstance)->Value();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  IntAna_Quadric
//---------------------------------------------------------------------

Macad::Occt::IntAna_Quadric::IntAna_Quadric()
    : Macad::Occt::BaseClass<::IntAna_Quadric>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Quadric();
}

Macad::Occt::IntAna_Quadric::IntAna_Quadric(Macad::Occt::Pln P)
    : Macad::Occt::BaseClass<::IntAna_Quadric>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_Quadric(*(gp_Pln*)pp_P);
}

Macad::Occt::IntAna_Quadric::IntAna_Quadric(Macad::Occt::gp_Sphere^ Sph)
    : Macad::Occt::BaseClass<::IntAna_Quadric>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Quadric(*(::gp_Sphere*)Sph->NativeInstance);
    System::GC::KeepAlive(Sph);
}

Macad::Occt::IntAna_Quadric::IntAna_Quadric(Macad::Occt::gp_Cylinder^ Cyl)
    : Macad::Occt::BaseClass<::IntAna_Quadric>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Quadric(*(::gp_Cylinder*)Cyl->NativeInstance);
    System::GC::KeepAlive(Cyl);
}

Macad::Occt::IntAna_Quadric::IntAna_Quadric(Macad::Occt::gp_Cone^ Cone)
    : Macad::Occt::BaseClass<::IntAna_Quadric>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_Quadric(*(::gp_Cone*)Cone->NativeInstance);
    System::GC::KeepAlive(Cone);
}

void Macad::Occt::IntAna_Quadric::SetQuadric(Macad::Occt::Pln P)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_Quadric*)_NativeInstance)->SetQuadric(*(gp_Pln*)pp_P);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_Quadric::SetQuadric(Macad::Occt::gp_Sphere^ Sph)
{
    ((::IntAna_Quadric*)_NativeInstance)->SetQuadric(*(::gp_Sphere*)Sph->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Sph);
}

void Macad::Occt::IntAna_Quadric::SetQuadric(Macad::Occt::gp_Cone^ Con)
{
    ((::IntAna_Quadric*)_NativeInstance)->SetQuadric(*(::gp_Cone*)Con->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Con);
}

void Macad::Occt::IntAna_Quadric::SetQuadric(Macad::Occt::gp_Cylinder^ Cyl)
{
    ((::IntAna_Quadric*)_NativeInstance)->SetQuadric(*(::gp_Cylinder*)Cyl->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cyl);
}

void Macad::Occt::IntAna_Quadric::Coefficients(double% xCXX, double% xCYY, double% xCZZ, double% xCXY, double% xCXZ, double% xCYZ, double% xCX, double% xCY, double% xCZ, double% xCCte)
{
    pin_ptr<double> pp_xCXX = &xCXX;
    pin_ptr<double> pp_xCYY = &xCYY;
    pin_ptr<double> pp_xCZZ = &xCZZ;
    pin_ptr<double> pp_xCXY = &xCXY;
    pin_ptr<double> pp_xCXZ = &xCXZ;
    pin_ptr<double> pp_xCYZ = &xCYZ;
    pin_ptr<double> pp_xCX = &xCX;
    pin_ptr<double> pp_xCY = &xCY;
    pin_ptr<double> pp_xCZ = &xCZ;
    pin_ptr<double> pp_xCCte = &xCCte;
    ((::IntAna_Quadric*)_NativeInstance)->Coefficients(*(double*)pp_xCXX, *(double*)pp_xCYY, *(double*)pp_xCZZ, *(double*)pp_xCXY, *(double*)pp_xCXZ, *(double*)pp_xCYZ, *(double*)pp_xCX, *(double*)pp_xCY, *(double*)pp_xCZ, *(double*)pp_xCCte);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_Quadric::NewCoefficients(double% xCXX, double% xCYY, double% xCZZ, double% xCXY, double% xCXZ, double% xCYZ, double% xCX, double% xCY, double% xCZ, double% xCCte, Macad::Occt::Ax3 Axis)
{
    pin_ptr<double> pp_xCXX = &xCXX;
    pin_ptr<double> pp_xCYY = &xCYY;
    pin_ptr<double> pp_xCZZ = &xCZZ;
    pin_ptr<double> pp_xCXY = &xCXY;
    pin_ptr<double> pp_xCXZ = &xCXZ;
    pin_ptr<double> pp_xCYZ = &xCYZ;
    pin_ptr<double> pp_xCX = &xCX;
    pin_ptr<double> pp_xCY = &xCY;
    pin_ptr<double> pp_xCZ = &xCZ;
    pin_ptr<double> pp_xCCte = &xCCte;
    pin_ptr<Macad::Occt::Ax3> pp_Axis = &Axis;
    ((::IntAna_Quadric*)_NativeInstance)->NewCoefficients(*(double*)pp_xCXX, *(double*)pp_xCYY, *(double*)pp_xCZZ, *(double*)pp_xCXY, *(double*)pp_xCXZ, *(double*)pp_xCYZ, *(double*)pp_xCX, *(double*)pp_xCY, *(double*)pp_xCZ, *(double*)pp_xCCte, *(gp_Ax3*)pp_Axis);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  IntAna_IntConicQuad
//---------------------------------------------------------------------

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad()
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad();
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Lin^ L, Macad::Occt::IntAna_Quadric^ Q)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Lin*)L->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Circ^ C, Macad::Occt::IntAna_Quadric^ Q)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Circ*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Elips^ E, Macad::Occt::IntAna_Quadric^ Q)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Elips*)E->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(E);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Parab^ P, Macad::Occt::IntAna_Quadric^ Q)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Parab*)P->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(P);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Hypr^ H, Macad::Occt::IntAna_Quadric^ Q)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Hypr*)H->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(H);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang, double Tol, double Len)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol, Len);
    System::GC::KeepAlive(L);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang, double Tol)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol, 0.0);
    System::GC::KeepAlive(L);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, 0.0, 0.0);
    System::GC::KeepAlive(L);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Circ^ C, Macad::Occt::Pln P, double Tolang, double Tol)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Circ*)C->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Elips^ E, Macad::Occt::Pln P, double Tolang, double Tol)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Elips*)E->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol);
    System::GC::KeepAlive(E);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Parab^ Pb, Macad::Occt::Pln P, double Tolang)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Parab*)Pb->NativeInstance, *(gp_Pln*)pp_P, Tolang);
    System::GC::KeepAlive(Pb);
}

Macad::Occt::IntAna_IntConicQuad::IntAna_IntConicQuad(Macad::Occt::gp_Hypr^ H, Macad::Occt::Pln P, double Tolang)
    : Macad::Occt::BaseClass<::IntAna_IntConicQuad>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_IntConicQuad(*(::gp_Hypr*)H->NativeInstance, *(gp_Pln*)pp_P, Tolang);
    System::GC::KeepAlive(H);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Lin^ L, Macad::Occt::IntAna_Quadric^ Q)
{
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Circ^ C, Macad::Occt::IntAna_Quadric^ Q)
{
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Circ*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Elips^ E, Macad::Occt::IntAna_Quadric^ Q)
{
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Elips*)E->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Parab^ P, Macad::Occt::IntAna_Quadric^ Q)
{
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Parab*)P->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(P);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Hypr^ H, Macad::Occt::IntAna_Quadric^ Q)
{
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Hypr*)H->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(H);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang, double Tol, double Len)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol, Len);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol, 0.0);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Lin^ L, Macad::Occt::Pln P, double Tolang)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, *(gp_Pln*)pp_P, Tolang, 0.0, 0.0);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Circ^ C, Macad::Occt::Pln P, double Tolang, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Circ*)C->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Elips^ E, Macad::Occt::Pln P, double Tolang, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Elips*)E->NativeInstance, *(gp_Pln*)pp_P, Tolang, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Parab^ Pb, Macad::Occt::Pln P, double Tolang)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Parab*)Pb->NativeInstance, *(gp_Pln*)pp_P, Tolang);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Pb);
}

void Macad::Occt::IntAna_IntConicQuad::Perform(Macad::Occt::gp_Hypr^ H, Macad::Occt::Pln P, double Tolang)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_IntConicQuad*)_NativeInstance)->Perform(*(::gp_Hypr*)H->NativeInstance, *(gp_Pln*)pp_P, Tolang);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(H);
}

bool Macad::Occt::IntAna_IntConicQuad::IsDone()
{
    bool _result = ((::IntAna_IntConicQuad*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_IntConicQuad::IsInQuadric()
{
    bool _result = ((::IntAna_IntConicQuad*)_NativeInstance)->IsInQuadric();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_IntConicQuad::IsParallel()
{
    bool _result = ((::IntAna_IntConicQuad*)_NativeInstance)->IsParallel();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna_IntConicQuad::NbPoints()
{
    int _result = ((::IntAna_IntConicQuad*)_NativeInstance)->NbPoints();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_IntConicQuad::Point(int N)
{
    ::gp_Pnt _nativeResult = ((::IntAna_IntConicQuad*)_NativeInstance)->Point(N);
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::IntAna_IntConicQuad::ParamOnConic(int N)
{
    double _result = ((::IntAna_IntConicQuad*)_NativeInstance)->ParamOnConic(N);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  IntAna_IntLinTorus
//---------------------------------------------------------------------

Macad::Occt::IntAna_IntLinTorus::IntAna_IntLinTorus()
    : Macad::Occt::BaseClass<::IntAna_IntLinTorus>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntLinTorus();
}

Macad::Occt::IntAna_IntLinTorus::IntAna_IntLinTorus(Macad::Occt::gp_Lin^ L, Macad::Occt::gp_Torus^ T)
    : Macad::Occt::BaseClass<::IntAna_IntLinTorus>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntLinTorus(*(::gp_Lin*)L->NativeInstance, *(::gp_Torus*)T->NativeInstance);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(T);
}

void Macad::Occt::IntAna_IntLinTorus::Perform(Macad::Occt::gp_Lin^ L, Macad::Occt::gp_Torus^ T)
{
    ((::IntAna_IntLinTorus*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, *(::gp_Torus*)T->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(T);
}

bool Macad::Occt::IntAna_IntLinTorus::IsDone()
{
    bool _result = ((::IntAna_IntLinTorus*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna_IntLinTorus::NbPoints()
{
    int _result = ((::IntAna_IntLinTorus*)_NativeInstance)->NbPoints();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_IntLinTorus::Value(int Index)
{
    ::gp_Pnt _nativeResult = ((::IntAna_IntLinTorus*)_NativeInstance)->Value(Index);
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::IntAna_IntLinTorus::ParamOnLine(int Index)
{
    double _result = ((::IntAna_IntLinTorus*)_NativeInstance)->ParamOnLine(Index);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::IntAna_IntLinTorus::ParamOnTorus(int Index, double% FI, double% THETA)
{
    pin_ptr<double> pp_FI = &FI;
    pin_ptr<double> pp_THETA = &THETA;
    ((::IntAna_IntLinTorus*)_NativeInstance)->ParamOnTorus(Index, *(double*)pp_FI, *(double*)pp_THETA);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  IntAna_IntQuadQuad
//---------------------------------------------------------------------

Macad::Occt::IntAna_IntQuadQuad::IntAna_IntQuadQuad()
    : Macad::Occt::BaseClass<::IntAna_IntQuadQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntQuadQuad();
}

Macad::Occt::IntAna_IntQuadQuad::IntAna_IntQuadQuad(Macad::Occt::gp_Cylinder^ C, Macad::Occt::IntAna_Quadric^ Q, double Tol)
    : Macad::Occt::BaseClass<::IntAna_IntQuadQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntQuadQuad(*(::gp_Cylinder*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance, Tol);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

Macad::Occt::IntAna_IntQuadQuad::IntAna_IntQuadQuad(Macad::Occt::gp_Cone^ C, Macad::Occt::IntAna_Quadric^ Q, double Tol)
    : Macad::Occt::BaseClass<::IntAna_IntQuadQuad>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_IntQuadQuad(*(::gp_Cone*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance, Tol);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntQuadQuad::Perform(Macad::Occt::gp_Cylinder^ C, Macad::Occt::IntAna_Quadric^ Q, double Tol)
{
    ((::IntAna_IntQuadQuad*)_NativeInstance)->Perform(*(::gp_Cylinder*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

void Macad::Occt::IntAna_IntQuadQuad::Perform(Macad::Occt::gp_Cone^ C, Macad::Occt::IntAna_Quadric^ Q, double Tol)
{
    ((::IntAna_IntQuadQuad*)_NativeInstance)->Perform(*(::gp_Cone*)C->NativeInstance, *(::IntAna_Quadric*)Q->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Q);
}

bool Macad::Occt::IntAna_IntQuadQuad::IsDone()
{
    bool _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_IntQuadQuad::IdenticalElements()
{
    bool _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->IdenticalElements();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna_IntQuadQuad::NbCurve()
{
    int _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->NbCurve();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::IntAna_Curve^ Macad::Occt::IntAna_IntQuadQuad::Curve(int N)
{
    ::IntAna_Curve* _result = new ::IntAna_Curve();
    *_result = (::IntAna_Curve)((::IntAna_IntQuadQuad*)_NativeInstance)->Curve(N);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna_Curve(_result);
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::IntAna_IntQuadQuad::NbPnt()
{
    int _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->NbPnt();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_IntQuadQuad::Point(int N)
{
    ::gp_Pnt _nativeResult = ((::IntAna_IntQuadQuad*)_NativeInstance)->Point(N);
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::IntAna_IntQuadQuad::Parameters(int N, double% U1, double% U2)
{
    pin_ptr<double> pp_U1 = &U1;
    pin_ptr<double> pp_U2 = &U2;
    ((::IntAna_IntQuadQuad*)_NativeInstance)->Parameters(N, *(double*)pp_U1, *(double*)pp_U2);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::IntAna_IntQuadQuad::HasNextCurve(int I)
{
    bool _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->HasNextCurve(I);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna_IntQuadQuad::NextCurve(int I, bool% theOpposite)
{
    pin_ptr<bool> pp_theOpposite = &theOpposite;
    int _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->NextCurve(I, *(bool*)pp_theOpposite);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna_IntQuadQuad::HasPreviousCurve(int I)
{
    bool _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->HasPreviousCurve(I);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna_IntQuadQuad::PreviousCurve(int I, bool% theOpposite)
{
    pin_ptr<bool> pp_theOpposite = &theOpposite;
    int _result = ((::IntAna_IntQuadQuad*)_NativeInstance)->PreviousCurve(I, *(bool*)pp_theOpposite);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  IntAna_QuadQuadGeo
//---------------------------------------------------------------------

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo()
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo();
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln P1, Macad::Occt::Pln P2, double TolAng, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P1 = &P1;
    pin_ptr<Macad::Occt::Pln> pp_P2 = &P2;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_P1, *(gp_Pln*)pp_P2, TolAng, Tol);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln P, Macad::Occt::gp_Cylinder^ C, double Tolang, double Tol, double H)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_P, *(::gp_Cylinder*)C->NativeInstance, Tolang, Tol, H);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln P, Macad::Occt::gp_Cylinder^ C, double Tolang, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_P, *(::gp_Cylinder*)C->NativeInstance, Tolang, Tol, 0.0);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln P, Macad::Occt::gp_Sphere^ S)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_P, *(::gp_Sphere*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln P, Macad::Occt::gp_Cone^ C, double Tolang, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_P, *(::gp_Cone*)C->NativeInstance, Tolang, Tol);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cylinder^ Cyl1, Macad::Occt::gp_Cylinder^ Cyl2, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cylinder*)Cyl1->NativeInstance, *(::gp_Cylinder*)Cyl2->NativeInstance, Tol);
    System::GC::KeepAlive(Cyl1);
    System::GC::KeepAlive(Cyl2);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Sphere^ Sph, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Sphere*)Sph->NativeInstance, Tol);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Sph);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Cone^ Con, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Cone*)Con->NativeInstance, Tol);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Con);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Sphere^ Sph1, Macad::Occt::gp_Sphere^ Sph2, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Sphere*)Sph1->NativeInstance, *(::gp_Sphere*)Sph2->NativeInstance, Tol);
    System::GC::KeepAlive(Sph1);
    System::GC::KeepAlive(Sph2);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Sphere^ Sph, Macad::Occt::gp_Cone^ Con, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Sphere*)Sph->NativeInstance, *(::gp_Cone*)Con->NativeInstance, Tol);
    System::GC::KeepAlive(Sph);
    System::GC::KeepAlive(Con);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cone^ Con1, Macad::Occt::gp_Cone^ Con2, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cone*)Con1->NativeInstance, *(::gp_Cone*)Con2->NativeInstance, Tol);
    System::GC::KeepAlive(Con1);
    System::GC::KeepAlive(Con2);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::Pln Pln, Macad::Occt::gp_Torus^ Tor, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pln> pp_Pln = &Pln;
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(gp_Pln*)pp_Pln, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(Tor);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Torus^ Tor, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Tor);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Cone^ Con, Macad::Occt::gp_Torus^ Tor, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Cone*)Con->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(Con);
    System::GC::KeepAlive(Tor);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Sphere^ Sph, Macad::Occt::gp_Torus^ Tor, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Sphere*)Sph->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(Sph);
    System::GC::KeepAlive(Tor);
}

Macad::Occt::IntAna_QuadQuadGeo::IntAna_QuadQuadGeo(Macad::Occt::gp_Torus^ Tor1, Macad::Occt::gp_Torus^ Tor2, double Tol)
    : Macad::Occt::BaseClass<::IntAna_QuadQuadGeo>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna_QuadQuadGeo(*(::gp_Torus*)Tor1->NativeInstance, *(::gp_Torus*)Tor2->NativeInstance, Tol);
    System::GC::KeepAlive(Tor1);
    System::GC::KeepAlive(Tor2);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln P1, Macad::Occt::Pln P2, double TolAng, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P1 = &P1;
    pin_ptr<Macad::Occt::Pln> pp_P2 = &P2;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_P1, *(gp_Pln*)pp_P2, TolAng, Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln P, Macad::Occt::gp_Cylinder^ C, double Tolang, double Tol, double H)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_P, *(::gp_Cylinder*)C->NativeInstance, Tolang, Tol, H);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln P, Macad::Occt::gp_Cylinder^ C, double Tolang, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_P, *(::gp_Cylinder*)C->NativeInstance, Tolang, Tol, 0.0);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln P, Macad::Occt::gp_Sphere^ S)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_P, *(::gp_Sphere*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln P, Macad::Occt::gp_Cone^ C, double Tolang, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_P = &P;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_P, *(::gp_Cone*)C->NativeInstance, Tolang, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cylinder^ Cyl1, Macad::Occt::gp_Cylinder^ Cyl2, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cylinder*)Cyl1->NativeInstance, *(::gp_Cylinder*)Cyl2->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cyl1);
    System::GC::KeepAlive(Cyl2);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Sphere^ Sph, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Sphere*)Sph->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Sph);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Cone^ Con, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Cone*)Con->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Con);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Sphere^ Sph1, Macad::Occt::gp_Sphere^ Sph2, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Sphere*)Sph1->NativeInstance, *(::gp_Sphere*)Sph2->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Sph1);
    System::GC::KeepAlive(Sph2);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Sphere^ Sph, Macad::Occt::gp_Cone^ Con, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Sphere*)Sph->NativeInstance, *(::gp_Cone*)Con->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Sph);
    System::GC::KeepAlive(Con);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cone^ Con1, Macad::Occt::gp_Cone^ Con2, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cone*)Con1->NativeInstance, *(::gp_Cone*)Con2->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Con1);
    System::GC::KeepAlive(Con2);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::Pln Pln, Macad::Occt::gp_Torus^ Tor, double Tol)
{
    pin_ptr<Macad::Occt::Pln> pp_Pln = &Pln;
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(gp_Pln*)pp_Pln, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Tor);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cylinder^ Cyl, Macad::Occt::gp_Torus^ Tor, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cylinder*)Cyl->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Cyl);
    System::GC::KeepAlive(Tor);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Cone^ Con, Macad::Occt::gp_Torus^ Tor, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Cone*)Con->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Con);
    System::GC::KeepAlive(Tor);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Sphere^ Sph, Macad::Occt::gp_Torus^ Tor, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Sphere*)Sph->NativeInstance, *(::gp_Torus*)Tor->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Sph);
    System::GC::KeepAlive(Tor);
}

void Macad::Occt::IntAna_QuadQuadGeo::Perform(Macad::Occt::gp_Torus^ Tor1, Macad::Occt::gp_Torus^ Tor2, double Tol)
{
    ((::IntAna_QuadQuadGeo*)_NativeInstance)->Perform(*(::gp_Torus*)Tor1->NativeInstance, *(::gp_Torus*)Tor2->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Tor1);
    System::GC::KeepAlive(Tor2);
}

bool Macad::Occt::IntAna_QuadQuadGeo::IsDone()
{
    bool _result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::IntAna_ResultType Macad::Occt::IntAna_QuadQuadGeo::TypeInter()
{
    ::IntAna_ResultType _result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->TypeInter();
    auto _return = (Macad::Occt::IntAna_ResultType)_result;
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::IntAna_QuadQuadGeo::NbSolutions()
{
    int _result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->NbSolutions();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_QuadQuadGeo::Point(int Num)
{
    ::gp_Pnt _nativeResult = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Point(Num);
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::gp_Lin^ Macad::Occt::IntAna_QuadQuadGeo::Line(int Num)
{
    ::gp_Lin* _result = new ::gp_Lin();
    *_result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Line(Num);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::gp_Lin(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::gp_Circ^ Macad::Occt::IntAna_QuadQuadGeo::Circle(int Num)
{
    ::gp_Circ* _result = new ::gp_Circ();
    *_result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Circle(Num);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::gp_Circ(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::gp_Elips^ Macad::Occt::IntAna_QuadQuadGeo::Ellipse(int Num)
{
    ::gp_Elips* _result = new ::gp_Elips();
    *_result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Ellipse(Num);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::gp_Elips(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::gp_Parab^ Macad::Occt::IntAna_QuadQuadGeo::Parabola(int Num)
{
    ::gp_Parab* _result = new ::gp_Parab();
    *_result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Parabola(Num);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::gp_Parab(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::gp_Hypr^ Macad::Occt::IntAna_QuadQuadGeo::Hyperbola(int Num)
{
    ::gp_Hypr* _result = new ::gp_Hypr();
    *_result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->Hyperbola(Num);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::gp_Hypr(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::IntAna_QuadQuadGeo::HasCommonGen()
{
    bool _result = ((::IntAna_QuadQuadGeo*)_NativeInstance)->HasCommonGen();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::IntAna_QuadQuadGeo::PChar()
{
    ::gp_Pnt _nativeResult = ((::IntAna_QuadQuadGeo*)_NativeInstance)->PChar();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}


