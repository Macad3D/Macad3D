// Generated wrapper code for package IntAna2d

#include "OcctPCH.h"
#include "IntAna2d.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "gp.h"


//---------------------------------------------------------------------
//  Class  IntAna2d_IntPoint
//---------------------------------------------------------------------

Macad::Occt::IntAna2d_IntPoint::IntAna2d_IntPoint(double X, double Y, double U1, double U2)
    : Macad::Occt::BaseClass<::IntAna2d_IntPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_IntPoint(X, Y, U1, U2);
}

Macad::Occt::IntAna2d_IntPoint::IntAna2d_IntPoint(double X, double Y, double U1)
    : Macad::Occt::BaseClass<::IntAna2d_IntPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_IntPoint(X, Y, U1);
}

Macad::Occt::IntAna2d_IntPoint::IntAna2d_IntPoint()
    : Macad::Occt::BaseClass<::IntAna2d_IntPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_IntPoint();
}

void Macad::Occt::IntAna2d_IntPoint::SetValue(double X, double Y, double U1, double U2)
{
    ((::IntAna2d_IntPoint*)_NativeInstance)->SetValue(X, Y, U1, U2);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna2d_IntPoint::SetValue(double X, double Y, double U1)
{
    ((::IntAna2d_IntPoint*)_NativeInstance)->SetValue(X, Y, U1);
    System::GC::KeepAlive(this);
}

Macad::Occt::Pnt2d Macad::Occt::IntAna2d_IntPoint::Value()
{
    ::gp_Pnt2d _nativeResult = ((::IntAna2d_IntPoint*)_NativeInstance)->Value();
    auto _return = Macad::Occt::Pnt2d(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::IntAna2d_IntPoint::SecondIsImplicit()
{
    bool _result = ((::IntAna2d_IntPoint*)_NativeInstance)->SecondIsImplicit();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::IntAna2d_IntPoint::ParamOnFirst()
{
    double _result = ((::IntAna2d_IntPoint*)_NativeInstance)->ParamOnFirst();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::IntAna2d_IntPoint::ParamOnSecond()
{
    double _result = ((::IntAna2d_IntPoint*)_NativeInstance)->ParamOnSecond();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  IntAna2d_Conic
//---------------------------------------------------------------------

Macad::Occt::IntAna2d_Conic::IntAna2d_Conic(Macad::Occt::gp_Circ2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_Conic>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_Conic(*(::gp_Circ2d*)C->NativeInstance);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_Conic::IntAna2d_Conic(Macad::Occt::gp_Lin2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_Conic>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_Conic(*(::gp_Lin2d*)C->NativeInstance);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_Conic::IntAna2d_Conic(Macad::Occt::gp_Parab2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_Conic>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_Conic(*(::gp_Parab2d*)C->NativeInstance);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_Conic::IntAna2d_Conic(Macad::Occt::gp_Hypr2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_Conic>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_Conic(*(::gp_Hypr2d*)C->NativeInstance);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_Conic::IntAna2d_Conic(Macad::Occt::gp_Elips2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_Conic>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_Conic(*(::gp_Elips2d*)C->NativeInstance);
    System::GC::KeepAlive(C);
}

double Macad::Occt::IntAna2d_Conic::Value(double X, double Y)
{
    double _result = ((::IntAna2d_Conic*)_NativeInstance)->Value(X, Y);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::XY Macad::Occt::IntAna2d_Conic::Grad(double X, double Y)
{
    ::gp_XY _nativeResult = ((::IntAna2d_Conic*)_NativeInstance)->Grad(X, Y);
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::IntAna2d_Conic::ValAndGrad(double X, double Y, double% Val, Macad::Occt::XY% Grd)
{
    pin_ptr<double> pp_Val = &Val;
    pin_ptr<Macad::Occt::XY> pp_Grd = &Grd;
    ((::IntAna2d_Conic*)_NativeInstance)->ValAndGrad(X, Y, *(double*)pp_Val, *(gp_XY*)pp_Grd);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna2d_Conic::Coefficients(double% A, double% B, double% C, double% D, double% E, double% F)
{
    pin_ptr<double> pp_A = &A;
    pin_ptr<double> pp_B = &B;
    pin_ptr<double> pp_C = &C;
    pin_ptr<double> pp_D = &D;
    pin_ptr<double> pp_E = &E;
    pin_ptr<double> pp_F = &F;
    ((::IntAna2d_Conic*)_NativeInstance)->Coefficients(*(double*)pp_A, *(double*)pp_B, *(double*)pp_C, *(double*)pp_D, *(double*)pp_E, *(double*)pp_F);
    System::GC::KeepAlive(this);
}

void Macad::Occt::IntAna2d_Conic::NewCoefficients(double% A, double% B, double% C, double% D, double% E, double% F, Macad::Occt::Ax2d Axis)
{
    pin_ptr<double> pp_A = &A;
    pin_ptr<double> pp_B = &B;
    pin_ptr<double> pp_C = &C;
    pin_ptr<double> pp_D = &D;
    pin_ptr<double> pp_E = &E;
    pin_ptr<double> pp_F = &F;
    pin_ptr<Macad::Occt::Ax2d> pp_Axis = &Axis;
    ((::IntAna2d_Conic*)_NativeInstance)->NewCoefficients(*(double*)pp_A, *(double*)pp_B, *(double*)pp_C, *(double*)pp_D, *(double*)pp_E, *(double*)pp_F, *(gp_Ax2d*)pp_Axis);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  IntAna2d_AnaIntersection
//---------------------------------------------------------------------

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection()
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection();
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Lin2d^ L1, Macad::Occt::gp_Lin2d^ L2)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Lin2d*)L1->NativeInstance, *(::gp_Lin2d*)L2->NativeInstance);
    System::GC::KeepAlive(L1);
    System::GC::KeepAlive(L2);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Circ2d^ C1, Macad::Occt::gp_Circ2d^ C2)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Circ2d*)C1->NativeInstance, *(::gp_Circ2d*)C2->NativeInstance);
    System::GC::KeepAlive(C1);
    System::GC::KeepAlive(C2);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Lin2d^ L, Macad::Occt::gp_Circ2d^ C)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Lin2d*)L->NativeInstance, *(::gp_Circ2d*)C->NativeInstance);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Lin2d^ L, Macad::Occt::IntAna2d_Conic^ C)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Lin2d*)L->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Circ2d^ C, Macad::Occt::IntAna2d_Conic^ Co)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Circ2d*)C->NativeInstance, *(::IntAna2d_Conic*)Co->NativeInstance);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Co);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Elips2d^ E, Macad::Occt::IntAna2d_Conic^ C)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Elips2d*)E->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(E);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Parab2d^ P, Macad::Occt::IntAna2d_Conic^ C)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Parab2d*)P->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(P);
    System::GC::KeepAlive(C);
}

Macad::Occt::IntAna2d_AnaIntersection::IntAna2d_AnaIntersection(Macad::Occt::gp_Hypr2d^ H, Macad::Occt::IntAna2d_Conic^ C)
    : Macad::Occt::BaseClass<::IntAna2d_AnaIntersection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::IntAna2d_AnaIntersection(*(::gp_Hypr2d*)H->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(H);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Lin2d^ L1, Macad::Occt::gp_Lin2d^ L2)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Lin2d*)L1->NativeInstance, *(::gp_Lin2d*)L2->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L1);
    System::GC::KeepAlive(L2);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Circ2d^ C1, Macad::Occt::gp_Circ2d^ C2)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Circ2d*)C1->NativeInstance, *(::gp_Circ2d*)C2->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C1);
    System::GC::KeepAlive(C2);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Lin2d^ L, Macad::Occt::gp_Circ2d^ C)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Lin2d*)L->NativeInstance, *(::gp_Circ2d*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Lin2d^ L, Macad::Occt::IntAna2d_Conic^ C)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Lin2d*)L->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Circ2d^ C, Macad::Occt::IntAna2d_Conic^ Co)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Circ2d*)C->NativeInstance, *(::IntAna2d_Conic*)Co->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
    System::GC::KeepAlive(Co);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Elips2d^ E, Macad::Occt::IntAna2d_Conic^ C)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Elips2d*)E->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Parab2d^ P, Macad::Occt::IntAna2d_Conic^ C)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Parab2d*)P->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(P);
    System::GC::KeepAlive(C);
}

void Macad::Occt::IntAna2d_AnaIntersection::Perform(Macad::Occt::gp_Hypr2d^ H, Macad::Occt::IntAna2d_Conic^ C)
{
    ((::IntAna2d_AnaIntersection*)_NativeInstance)->Perform(*(::gp_Hypr2d*)H->NativeInstance, *(::IntAna2d_Conic*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(H);
    System::GC::KeepAlive(C);
}

bool Macad::Occt::IntAna2d_AnaIntersection::IsDone()
{
    bool _result = ((::IntAna2d_AnaIntersection*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna2d_AnaIntersection::IsEmpty()
{
    bool _result = ((::IntAna2d_AnaIntersection*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna2d_AnaIntersection::IdenticalElements()
{
    bool _result = ((::IntAna2d_AnaIntersection*)_NativeInstance)->IdenticalElements();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::IntAna2d_AnaIntersection::ParallelElements()
{
    bool _result = ((::IntAna2d_AnaIntersection*)_NativeInstance)->ParallelElements();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::IntAna2d_AnaIntersection::NbPoints()
{
    int _result = ((::IntAna2d_AnaIntersection*)_NativeInstance)->NbPoints();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::IntAna2d_IntPoint^ Macad::Occt::IntAna2d_AnaIntersection::Point(int N)
{
    ::IntAna2d_IntPoint* _result = new ::IntAna2d_IntPoint();
    *_result = (::IntAna2d_IntPoint)((::IntAna2d_AnaIntersection*)_NativeInstance)->Point(N);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::IntAna2d_IntPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}


