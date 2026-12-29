// Generated wrapper code for package BRepLProp

#include "OcctPCH.h"
#include "BRepLProp.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "GeomAbs.h"
#include "BRepAdaptor.h"
#include "gp.h"


//---------------------------------------------------------------------
//  Class  BRepLProp
//---------------------------------------------------------------------

Macad::Occt::BRepLProp::BRepLProp()
    : Macad::Occt::BaseClass<::BRepLProp>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp();
}

Macad::Occt::GeomAbs_Shape Macad::Occt::BRepLProp::Continuity(Macad::Occt::BRepAdaptor_Curve^ C1, Macad::Occt::BRepAdaptor_Curve^ C2, double u1, double u2, double tl, double ta)
{
    ::GeomAbs_Shape _result = ::BRepLProp::Continuity(*(::BRepAdaptor_Curve*)C1->NativeInstance, *(::BRepAdaptor_Curve*)C2->NativeInstance, u1, u2, tl, ta);
    auto _return = (Macad::Occt::GeomAbs_Shape)_result;
    System::GC::KeepAlive(C1);
    System::GC::KeepAlive(C2);
    return _return;
}

Macad::Occt::GeomAbs_Shape Macad::Occt::BRepLProp::Continuity(Macad::Occt::BRepAdaptor_Curve^ C1, Macad::Occt::BRepAdaptor_Curve^ C2, double u1, double u2)
{
    ::GeomAbs_Shape _result = ::BRepLProp::Continuity(*(::BRepAdaptor_Curve*)C1->NativeInstance, *(::BRepAdaptor_Curve*)C2->NativeInstance, u1, u2);
    auto _return = (Macad::Occt::GeomAbs_Shape)_result;
    System::GC::KeepAlive(C1);
    System::GC::KeepAlive(C2);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepLProp_CurveTool
//---------------------------------------------------------------------

Macad::Occt::BRepLProp_CurveTool::BRepLProp_CurveTool()
    : Macad::Occt::BaseClass<::BRepLProp_CurveTool>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_CurveTool();
}

void Macad::Occt::BRepLProp_CurveTool::Value(Macad::Occt::BRepAdaptor_Curve^ C, double U, Macad::Occt::Pnt% P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ::BRepLProp_CurveTool::Value(*(::BRepAdaptor_Curve*)C->NativeInstance, U, *(gp_Pnt*)pp_P);
    System::GC::KeepAlive(C);
}

void Macad::Occt::BRepLProp_CurveTool::D1(Macad::Occt::BRepAdaptor_Curve^ C, double U, Macad::Occt::Pnt% P, Macad::Occt::Vec% V1)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_V1 = &V1;
    ::BRepLProp_CurveTool::D1(*(::BRepAdaptor_Curve*)C->NativeInstance, U, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_V1);
    System::GC::KeepAlive(C);
}

void Macad::Occt::BRepLProp_CurveTool::D2(Macad::Occt::BRepAdaptor_Curve^ C, double U, Macad::Occt::Pnt% P, Macad::Occt::Vec% V1, Macad::Occt::Vec% V2)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_V1 = &V1;
    pin_ptr<Macad::Occt::Vec> pp_V2 = &V2;
    ::BRepLProp_CurveTool::D2(*(::BRepAdaptor_Curve*)C->NativeInstance, U, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_V1, *(gp_Vec*)pp_V2);
    System::GC::KeepAlive(C);
}

void Macad::Occt::BRepLProp_CurveTool::D3(Macad::Occt::BRepAdaptor_Curve^ C, double U, Macad::Occt::Pnt% P, Macad::Occt::Vec% V1, Macad::Occt::Vec% V2, Macad::Occt::Vec% V3)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_V1 = &V1;
    pin_ptr<Macad::Occt::Vec> pp_V2 = &V2;
    pin_ptr<Macad::Occt::Vec> pp_V3 = &V3;
    ::BRepLProp_CurveTool::D3(*(::BRepAdaptor_Curve*)C->NativeInstance, U, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_V1, *(gp_Vec*)pp_V2, *(gp_Vec*)pp_V3);
    System::GC::KeepAlive(C);
}

int Macad::Occt::BRepLProp_CurveTool::Continuity(Macad::Occt::BRepAdaptor_Curve^ C)
{
    int _result = ::BRepLProp_CurveTool::Continuity(*(::BRepAdaptor_Curve*)C->NativeInstance);
    System::GC::KeepAlive(C);
    return _result;
}

double Macad::Occt::BRepLProp_CurveTool::FirstParameter(Macad::Occt::BRepAdaptor_Curve^ C)
{
    double _result = ::BRepLProp_CurveTool::FirstParameter(*(::BRepAdaptor_Curve*)C->NativeInstance);
    System::GC::KeepAlive(C);
    return _result;
}

double Macad::Occt::BRepLProp_CurveTool::LastParameter(Macad::Occt::BRepAdaptor_Curve^ C)
{
    double _result = ::BRepLProp_CurveTool::LastParameter(*(::BRepAdaptor_Curve*)C->NativeInstance);
    System::GC::KeepAlive(C);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BRepLProp_CLProps
//---------------------------------------------------------------------

Macad::Occt::BRepLProp_CLProps::BRepLProp_CLProps(Macad::Occt::BRepAdaptor_Curve^ C, int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_CLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_CLProps(*(::BRepAdaptor_Curve*)C->NativeInstance, N, Resolution);
    System::GC::KeepAlive(C);
}

Macad::Occt::BRepLProp_CLProps::BRepLProp_CLProps(Macad::Occt::BRepAdaptor_Curve^ C, double U, int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_CLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_CLProps(*(::BRepAdaptor_Curve*)C->NativeInstance, U, N, Resolution);
    System::GC::KeepAlive(C);
}

Macad::Occt::BRepLProp_CLProps::BRepLProp_CLProps(int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_CLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_CLProps(N, Resolution);
}

void Macad::Occt::BRepLProp_CLProps::SetParameter(double U)
{
    ((::BRepLProp_CLProps*)_NativeInstance)->SetParameter(U);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepLProp_CLProps::SetCurve(Macad::Occt::BRepAdaptor_Curve^ C)
{
    ((::BRepLProp_CLProps*)_NativeInstance)->SetCurve(*(::BRepAdaptor_Curve*)C->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

Macad::Occt::Pnt Macad::Occt::BRepLProp_CLProps::Value()
{
    ::gp_Pnt _nativeResult = ((::BRepLProp_CLProps*)_NativeInstance)->Value();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_CLProps::D1()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_CLProps*)_NativeInstance)->D1();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_CLProps::D2()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_CLProps*)_NativeInstance)->D2();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_CLProps::D3()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_CLProps*)_NativeInstance)->D3();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepLProp_CLProps::IsTangentDefined()
{
    bool _result = ((::BRepLProp_CLProps*)_NativeInstance)->IsTangentDefined();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepLProp_CLProps::Tangent(Macad::Occt::Dir% D)
{
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::BRepLProp_CLProps*)_NativeInstance)->Tangent(*(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

double Macad::Occt::BRepLProp_CLProps::Curvature()
{
    double _result = ((::BRepLProp_CLProps*)_NativeInstance)->Curvature();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepLProp_CLProps::Normal(Macad::Occt::Dir% N)
{
    pin_ptr<Macad::Occt::Dir> pp_N = &N;
    ((::BRepLProp_CLProps*)_NativeInstance)->Normal(*(gp_Dir*)pp_N);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepLProp_CLProps::CentreOfCurvature(Macad::Occt::Pnt% P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::BRepLProp_CLProps*)_NativeInstance)->CentreOfCurvature(*(gp_Pnt*)pp_P);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BRepLProp_SurfaceTool
//---------------------------------------------------------------------

Macad::Occt::BRepLProp_SurfaceTool::BRepLProp_SurfaceTool()
    : Macad::Occt::BaseClass<::BRepLProp_SurfaceTool>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_SurfaceTool();
}

void Macad::Occt::BRepLProp_SurfaceTool::Value(Macad::Occt::BRepAdaptor_Surface^ S, double U, double V, Macad::Occt::Pnt% P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ::BRepLProp_SurfaceTool::Value(*(::BRepAdaptor_Surface*)S->NativeInstance, U, V, *(gp_Pnt*)pp_P);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepLProp_SurfaceTool::D1(Macad::Occt::BRepAdaptor_Surface^ S, double U, double V, Macad::Occt::Pnt% P, Macad::Occt::Vec% D1U, Macad::Occt::Vec% D1V)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_D1U = &D1U;
    pin_ptr<Macad::Occt::Vec> pp_D1V = &D1V;
    ::BRepLProp_SurfaceTool::D1(*(::BRepAdaptor_Surface*)S->NativeInstance, U, V, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_D1U, *(gp_Vec*)pp_D1V);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepLProp_SurfaceTool::D2(Macad::Occt::BRepAdaptor_Surface^ S, double U, double V, Macad::Occt::Pnt% P, Macad::Occt::Vec% D1U, Macad::Occt::Vec% D1V, Macad::Occt::Vec% D2U, Macad::Occt::Vec% D2V, Macad::Occt::Vec% DUV)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<Macad::Occt::Vec> pp_D1U = &D1U;
    pin_ptr<Macad::Occt::Vec> pp_D1V = &D1V;
    pin_ptr<Macad::Occt::Vec> pp_D2U = &D2U;
    pin_ptr<Macad::Occt::Vec> pp_D2V = &D2V;
    pin_ptr<Macad::Occt::Vec> pp_DUV = &DUV;
    ::BRepLProp_SurfaceTool::D2(*(::BRepAdaptor_Surface*)S->NativeInstance, U, V, *(gp_Pnt*)pp_P, *(gp_Vec*)pp_D1U, *(gp_Vec*)pp_D1V, *(gp_Vec*)pp_D2U, *(gp_Vec*)pp_D2V, *(gp_Vec*)pp_DUV);
    System::GC::KeepAlive(S);
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SurfaceTool::DN(Macad::Occt::BRepAdaptor_Surface^ S, double U, double V, int IU, int IV)
{
    ::gp_Vec _nativeResult = ::BRepLProp_SurfaceTool::DN(*(::BRepAdaptor_Surface*)S->NativeInstance, U, V, IU, IV);
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(S);
    return _return;
}

int Macad::Occt::BRepLProp_SurfaceTool::Continuity(Macad::Occt::BRepAdaptor_Surface^ S)
{
    int _result = ::BRepLProp_SurfaceTool::Continuity(*(::BRepAdaptor_Surface*)S->NativeInstance);
    System::GC::KeepAlive(S);
    return _result;
}

void Macad::Occt::BRepLProp_SurfaceTool::Bounds(Macad::Occt::BRepAdaptor_Surface^ S, double% U1, double% V1, double% U2, double% V2)
{
    pin_ptr<double> pp_U1 = &U1;
    pin_ptr<double> pp_V1 = &V1;
    pin_ptr<double> pp_U2 = &U2;
    pin_ptr<double> pp_V2 = &V2;
    ::BRepLProp_SurfaceTool::Bounds(*(::BRepAdaptor_Surface*)S->NativeInstance, *(double*)pp_U1, *(double*)pp_V1, *(double*)pp_U2, *(double*)pp_V2);
    System::GC::KeepAlive(S);
}



//---------------------------------------------------------------------
//  Class  BRepLProp_SLProps
//---------------------------------------------------------------------

Macad::Occt::BRepLProp_SLProps::BRepLProp_SLProps(Macad::Occt::BRepAdaptor_Surface^ S, double U, double V, int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_SLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_SLProps(*(::BRepAdaptor_Surface*)S->NativeInstance, U, V, N, Resolution);
    System::GC::KeepAlive(S);
}

Macad::Occt::BRepLProp_SLProps::BRepLProp_SLProps(Macad::Occt::BRepAdaptor_Surface^ S, int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_SLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_SLProps(*(::BRepAdaptor_Surface*)S->NativeInstance, N, Resolution);
    System::GC::KeepAlive(S);
}

Macad::Occt::BRepLProp_SLProps::BRepLProp_SLProps(int N, double Resolution)
    : Macad::Occt::BaseClass<::BRepLProp_SLProps>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepLProp_SLProps(N, Resolution);
}

void Macad::Occt::BRepLProp_SLProps::SetSurface(Macad::Occt::BRepAdaptor_Surface^ S)
{
    ((::BRepLProp_SLProps*)_NativeInstance)->SetSurface(*(::BRepAdaptor_Surface*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepLProp_SLProps::SetParameters(double U, double V)
{
    ((::BRepLProp_SLProps*)_NativeInstance)->SetParameters(U, V);
    System::GC::KeepAlive(this);
}

Macad::Occt::Pnt Macad::Occt::BRepLProp_SLProps::Value()
{
    ::gp_Pnt _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->Value();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SLProps::D1U()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->D1U();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SLProps::D1V()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->D1V();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SLProps::D2U()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->D2U();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SLProps::D2V()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->D2V();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Vec Macad::Occt::BRepLProp_SLProps::DUV()
{
    ::gp_Vec _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->DUV();
    auto _return = Macad::Occt::Vec(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepLProp_SLProps::IsTangentUDefined()
{
    bool _result = ((::BRepLProp_SLProps*)_NativeInstance)->IsTangentUDefined();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepLProp_SLProps::TangentU(Macad::Occt::Dir% D)
{
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::BRepLProp_SLProps*)_NativeInstance)->TangentU(*(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepLProp_SLProps::IsTangentVDefined()
{
    bool _result = ((::BRepLProp_SLProps*)_NativeInstance)->IsTangentVDefined();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepLProp_SLProps::TangentV(Macad::Occt::Dir% D)
{
    pin_ptr<Macad::Occt::Dir> pp_D = &D;
    ((::BRepLProp_SLProps*)_NativeInstance)->TangentV(*(gp_Dir*)pp_D);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepLProp_SLProps::IsNormalDefined()
{
    bool _result = ((::BRepLProp_SLProps*)_NativeInstance)->IsNormalDefined();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Dir Macad::Occt::BRepLProp_SLProps::Normal()
{
    ::gp_Dir _nativeResult = ((::BRepLProp_SLProps*)_NativeInstance)->Normal();
    auto _return = Macad::Occt::Dir(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepLProp_SLProps::IsCurvatureDefined()
{
    bool _result = ((::BRepLProp_SLProps*)_NativeInstance)->IsCurvatureDefined();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepLProp_SLProps::IsUmbilic()
{
    bool _result = ((::BRepLProp_SLProps*)_NativeInstance)->IsUmbilic();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepLProp_SLProps::MaxCurvature()
{
    double _result = ((::BRepLProp_SLProps*)_NativeInstance)->MaxCurvature();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepLProp_SLProps::MinCurvature()
{
    double _result = ((::BRepLProp_SLProps*)_NativeInstance)->MinCurvature();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepLProp_SLProps::CurvatureDirections(Macad::Occt::Dir% MaxD, Macad::Occt::Dir% MinD)
{
    pin_ptr<Macad::Occt::Dir> pp_MaxD = &MaxD;
    pin_ptr<Macad::Occt::Dir> pp_MinD = &MinD;
    ((::BRepLProp_SLProps*)_NativeInstance)->CurvatureDirections(*(gp_Dir*)pp_MaxD, *(gp_Dir*)pp_MinD);
    System::GC::KeepAlive(this);
}

double Macad::Occt::BRepLProp_SLProps::MeanCurvature()
{
    double _result = ((::BRepLProp_SLProps*)_NativeInstance)->MeanCurvature();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepLProp_SLProps::GaussianCurvature()
{
    double _result = ((::BRepLProp_SLProps*)_NativeInstance)->GaussianCurvature();
    System::GC::KeepAlive(this);
    return _result;
}


