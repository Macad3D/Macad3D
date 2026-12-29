// Generated wrapper code for package ShapeUpgrade

#include "OcctPCH.h"
#include "ShapeUpgrade.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "Geom.h"
#include "Geom2d.h"
#include "ShapeBuild.h"
#include "TColStd.h"
#include "TopoDS.h"
#include "TopLoc.h"
#include "ShapeAnalysis.h"
#include "TopTools.h"
#include "TopAbs.h"
#include "Message.h"
#include "GeomAbs.h"
#include "BRepTools.h"


//---------------------------------------------------------------------
//  Class  ShapeUpgrade
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade::ShapeUpgrade()
    : Macad::Occt::BaseClass<::ShapeUpgrade>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade();
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_Tool
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_Tool::ShapeUpgrade_Tool()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_Tool();
}

void Macad::Occt::ShapeUpgrade_Tool::Set(Macad::Occt::ShapeUpgrade_Tool^ tool)
{
    ((::ShapeUpgrade_Tool*)_NativeInstance)->Set(Handle(::ShapeUpgrade_Tool)(tool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(tool);
}

void Macad::Occt::ShapeUpgrade_Tool::SetContext(Macad::Occt::ShapeBuild_ReShape^ context)
{
    ((::ShapeUpgrade_Tool*)_NativeInstance)->SetContext(Handle(::ShapeBuild_ReShape)(context->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(context);
}

Macad::Occt::ShapeBuild_ReShape^ Macad::Occt::ShapeUpgrade_Tool::Context()
{
    Handle(::ShapeBuild_ReShape) _result = ((::ShapeUpgrade_Tool*)_NativeInstance)->Context();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeBuild_ReShape::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_Tool::SetPrecision(double preci)
{
    ((::ShapeUpgrade_Tool*)_NativeInstance)->SetPrecision(preci);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeUpgrade_Tool::Precision()
{
    double _result = ((::ShapeUpgrade_Tool*)_NativeInstance)->Precision();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_Tool::SetMinTolerance(double mintol)
{
    ((::ShapeUpgrade_Tool*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeUpgrade_Tool::MinTolerance()
{
    double _result = ((::ShapeUpgrade_Tool*)_NativeInstance)->MinTolerance();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_Tool::SetMaxTolerance(double maxtol)
{
    ((::ShapeUpgrade_Tool*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeUpgrade_Tool::MaxTolerance()
{
    double _result = ((::ShapeUpgrade_Tool*)_NativeInstance)->MaxTolerance();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::ShapeUpgrade_Tool::LimitTolerance(double toler)
{
    double _result = ((::ShapeUpgrade_Tool*)_NativeInstance)->LimitTolerance(toler);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeUpgrade_Tool^ Macad::Occt::ShapeUpgrade_Tool::CreateDowncasted(::ShapeUpgrade_Tool* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_EdgeDivide)))
        return Macad::Occt::ShapeUpgrade_EdgeDivide::CreateDowncasted((::ShapeUpgrade_EdgeDivide*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_WireDivide)))
        return Macad::Occt::ShapeUpgrade_WireDivide::CreateDowncasted((::ShapeUpgrade_WireDivide*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_FaceDivide)))
        return Macad::Occt::ShapeUpgrade_FaceDivide::CreateDowncasted((::ShapeUpgrade_FaceDivide*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_FixSmallCurves)))
        return Macad::Occt::ShapeUpgrade_FixSmallCurves::CreateDowncasted((::ShapeUpgrade_FixSmallCurves*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_RemoveInternalWires)))
        return Macad::Occt::ShapeUpgrade_RemoveInternalWires::CreateDowncasted((::ShapeUpgrade_RemoveInternalWires*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_Tool( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitCurve
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitCurve::ShapeUpgrade_SplitCurve()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitCurve();
}

void Macad::Occt::ShapeUpgrade_SplitCurve::Init(double First, double Last)
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->Init(First, Last);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve::SetSplitValues(Macad::Occt::TColStd_HSequenceOfReal^ SplitValues)
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->SetSplitValues(Handle(::TColStd_HSequenceOfReal)(SplitValues->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SplitValues);
}

void Macad::Occt::ShapeUpgrade_SplitCurve::Build(bool Segment)
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_SplitCurve::SplitValues()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->SplitValues();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_SplitCurve::Compute()
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->Compute();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve::Perform(bool Segment)
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->Perform(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve::Perform()
{
    ((::ShapeUpgrade_SplitCurve*)_NativeInstance)->Perform(true);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitCurve^ Macad::Occt::ShapeUpgrade_SplitCurve::CreateDowncasted(::ShapeUpgrade_SplitCurve* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitCurve3d)))
        return Macad::Occt::ShapeUpgrade_SplitCurve3d::CreateDowncasted((::ShapeUpgrade_SplitCurve3d*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitCurve2d)))
        return Macad::Occt::ShapeUpgrade_SplitCurve2d::CreateDowncasted((::ShapeUpgrade_SplitCurve2d*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_SplitCurve( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitCurve2d
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitCurve2d::ShapeUpgrade_SplitCurve2d()
    : Macad::Occt::ShapeUpgrade_SplitCurve(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitCurve2d();
}

void Macad::Occt::ShapeUpgrade_SplitCurve2d::Init(Macad::Occt::Geom2d_Curve^ C)
{
    ((::ShapeUpgrade_SplitCurve2d*)_NativeInstance)->Init(Handle(::Geom2d_Curve)(C->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::ShapeUpgrade_SplitCurve2d::Init(Macad::Occt::Geom2d_Curve^ C, double First, double Last)
{
    ((::ShapeUpgrade_SplitCurve2d*)_NativeInstance)->Init(Handle(::Geom2d_Curve)(C->NativeInstance), First, Last);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::ShapeUpgrade_SplitCurve2d::Build(bool Segment)
{
    ((::ShapeUpgrade_SplitCurve2d*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitCurve2d^ Macad::Occt::ShapeUpgrade_SplitCurve2d::CreateDowncasted(::ShapeUpgrade_SplitCurve2d* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_ConvertCurve2dToBezier)))
        return Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::CreateDowncasted((::ShapeUpgrade_ConvertCurve2dToBezier*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitCurve2dContinuity)))
        return Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::CreateDowncasted((::ShapeUpgrade_SplitCurve2dContinuity*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_SplitCurve2d( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_EdgeDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_EdgeDivide::ShapeUpgrade_EdgeDivide()
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_EdgeDivide();
}

void Macad::Occt::ShapeUpgrade_EdgeDivide::Clear()
{
    ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_EdgeDivide::SetFace(Macad::Occt::TopoDS_Face^ F)
{
    ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->SetFace(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

bool Macad::Occt::ShapeUpgrade_EdgeDivide::Compute(Macad::Occt::TopoDS_Edge^ E)
{
    bool _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->Compute(*(::TopoDS_Edge*)E->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_EdgeDivide::HasCurve2d()
{
    bool _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->HasCurve2d();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_EdgeDivide::HasCurve3d()
{
    bool _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->HasCurve3d();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_EdgeDivide::Knots2d()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->Knots2d();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_EdgeDivide::Knots3d()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->Knots3d();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_EdgeDivide::SetSplitCurve2dTool(Macad::Occt::ShapeUpgrade_SplitCurve2d^ splitCurve2dTool)
{
    ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->SetSplitCurve2dTool(Handle(::ShapeUpgrade_SplitCurve2d)(splitCurve2dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve2dTool);
}

void Macad::Occt::ShapeUpgrade_EdgeDivide::SetSplitCurve3dTool(Macad::Occt::ShapeUpgrade_SplitCurve3d^ splitCurve3dTool)
{
    ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->SetSplitCurve3dTool(Handle(::ShapeUpgrade_SplitCurve3d)(splitCurve3dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve3dTool);
}

Macad::Occt::ShapeUpgrade_SplitCurve2d^ Macad::Occt::ShapeUpgrade_EdgeDivide::GetSplitCurve2dTool()
{
    Handle(::ShapeUpgrade_SplitCurve2d) _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->GetSplitCurve2dTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_SplitCurve2d::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_SplitCurve3d^ Macad::Occt::ShapeUpgrade_EdgeDivide::GetSplitCurve3dTool()
{
    Handle(::ShapeUpgrade_SplitCurve3d) _result = ((::ShapeUpgrade_EdgeDivide*)_NativeInstance)->GetSplitCurve3dTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_SplitCurve3d::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_EdgeDivide^ Macad::Occt::ShapeUpgrade_EdgeDivide::CreateDowncasted(::ShapeUpgrade_EdgeDivide* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_ClosedEdgeDivide)))
        return Macad::Occt::ShapeUpgrade_ClosedEdgeDivide::CreateDowncasted((::ShapeUpgrade_ClosedEdgeDivide*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_EdgeDivide( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ClosedEdgeDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ClosedEdgeDivide::ShapeUpgrade_ClosedEdgeDivide()
    : Macad::Occt::ShapeUpgrade_EdgeDivide(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ClosedEdgeDivide();
}

bool Macad::Occt::ShapeUpgrade_ClosedEdgeDivide::Compute(Macad::Occt::TopoDS_Edge^ anEdge)
{
    bool _result = ((::ShapeUpgrade_ClosedEdgeDivide*)_NativeInstance)->Compute(*(::TopoDS_Edge*)anEdge->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(anEdge);
    return _result;
}

Macad::Occt::ShapeUpgrade_ClosedEdgeDivide^ Macad::Occt::ShapeUpgrade_ClosedEdgeDivide::CreateDowncasted(::ShapeUpgrade_ClosedEdgeDivide* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_ClosedEdgeDivide( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitSurface
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitSurface::ShapeUpgrade_SplitSurface()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitSurface();
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Init(Macad::Occt::Geom_Surface^ S)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Init(Handle(::Geom_Surface)(S->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Init(Macad::Occt::Geom_Surface^ S, double UFirst, double ULast, double VFirst, double VLast, double theArea)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Init(Handle(::Geom_Surface)(S->NativeInstance), UFirst, ULast, VFirst, VLast, theArea);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Init(Macad::Occt::Geom_Surface^ S, double UFirst, double ULast, double VFirst, double VLast)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Init(Handle(::Geom_Surface)(S->NativeInstance), UFirst, ULast, VFirst, VLast, 0.);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::SetUSplitValues(Macad::Occt::TColStd_HSequenceOfReal^ UValues)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->SetUSplitValues(Handle(::TColStd_HSequenceOfReal)(UValues->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(UValues);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::SetVSplitValues(Macad::Occt::TColStd_HSequenceOfReal^ VValues)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->SetVSplitValues(Handle(::TColStd_HSequenceOfReal)(VValues->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(VValues);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Build(bool Segment)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Compute(bool Segment)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Compute(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Compute()
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Compute(true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Perform(bool Segment)
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Perform(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurface::Perform()
{
    ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->Perform(true);
    System::GC::KeepAlive(this);
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_SplitSurface::USplitValues()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->USplitValues();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_SplitSurface::VSplitValues()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_SplitSurface*)_NativeInstance)->VSplitValues();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_SplitSurface^ Macad::Occt::ShapeUpgrade_SplitSurface::CreateDowncasted(::ShapeUpgrade_SplitSurface* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_ConvertSurfaceToBezierBasis)))
        return Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::CreateDowncasted((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitSurfaceAngle)))
        return Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::CreateDowncasted((::ShapeUpgrade_SplitSurfaceAngle*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitSurfaceArea)))
        return Macad::Occt::ShapeUpgrade_SplitSurfaceArea::CreateDowncasted((::ShapeUpgrade_SplitSurfaceArea*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitSurfaceContinuity)))
        return Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::CreateDowncasted((::ShapeUpgrade_SplitSurfaceContinuity*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_SplitSurface( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_WireDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_WireDivide::ShapeUpgrade_WireDivide()
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_WireDivide();
}

void Macad::Occt::ShapeUpgrade_WireDivide::Init(Macad::Occt::TopoDS_Wire^ W, Macad::Occt::TopoDS_Face^ F)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->Init(*(::TopoDS_Wire*)W->NativeInstance, *(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(W);
    System::GC::KeepAlive(F);
}

void Macad::Occt::ShapeUpgrade_WireDivide::Init(Macad::Occt::TopoDS_Wire^ W, Macad::Occt::Geom_Surface^ S)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->Init(*(::TopoDS_Wire*)W->NativeInstance, Handle(::Geom_Surface)(S->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(W);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_WireDivide::Load(Macad::Occt::TopoDS_Wire^ W)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->Load(*(::TopoDS_Wire*)W->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(W);
}

void Macad::Occt::ShapeUpgrade_WireDivide::Load(Macad::Occt::TopoDS_Edge^ E)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->Load(*(::TopoDS_Edge*)E->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(E);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetFace(Macad::Occt::TopoDS_Face^ F)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetFace(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetSurface(Macad::Occt::Geom_Surface^ S)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetSurface(Handle(::Geom_Surface)(S->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetSurface(Macad::Occt::Geom_Surface^ S, Macad::Occt::TopLoc_Location^ L)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetSurface(Handle(::Geom_Surface)(S->NativeInstance), *(::TopLoc_Location*)L->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    System::GC::KeepAlive(L);
}

void Macad::Occt::ShapeUpgrade_WireDivide::Perform()
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Wire^ Macad::Occt::ShapeUpgrade_WireDivide::Wire()
{
    ::TopoDS_Wire* _result = new ::TopoDS_Wire();
    *_result = (::TopoDS_Wire)((::ShapeUpgrade_WireDivide*)_NativeInstance)->Wire();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Wire(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetSplitCurve3dTool(Macad::Occt::ShapeUpgrade_SplitCurve3d^ splitCurve3dTool)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetSplitCurve3dTool(Handle(::ShapeUpgrade_SplitCurve3d)(splitCurve3dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve3dTool);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetSplitCurve2dTool(Macad::Occt::ShapeUpgrade_SplitCurve2d^ splitCurve2dTool)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetSplitCurve2dTool(Handle(::ShapeUpgrade_SplitCurve2d)(splitCurve2dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve2dTool);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetTransferParamTool(Macad::Occt::ShapeAnalysis_TransferParameters^ TransferParam)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetTransferParamTool(Handle(::ShapeAnalysis_TransferParameters)(TransferParam->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(TransferParam);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetEdgeDivideTool(Macad::Occt::ShapeUpgrade_EdgeDivide^ edgeDivideTool)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetEdgeDivideTool(Handle(::ShapeUpgrade_EdgeDivide)(edgeDivideTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(edgeDivideTool);
}

Macad::Occt::ShapeUpgrade_EdgeDivide^ Macad::Occt::ShapeUpgrade_WireDivide::GetEdgeDivideTool()
{
    Handle(::ShapeUpgrade_EdgeDivide) _result = ((::ShapeUpgrade_WireDivide*)_NativeInstance)->GetEdgeDivideTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_EdgeDivide::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeAnalysis_TransferParameters^ Macad::Occt::ShapeUpgrade_WireDivide::GetTransferParamTool()
{
    Handle(::ShapeAnalysis_TransferParameters) _result = ((::ShapeUpgrade_WireDivide*)_NativeInstance)->GetTransferParamTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeAnalysis_TransferParameters::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetEdgeMode(int EdgeMode)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetEdgeMode(EdgeMode);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_WireDivide::SetFixSmallCurveTool(Macad::Occt::ShapeUpgrade_FixSmallCurves^ FixSmallCurvesTool)
{
    ((::ShapeUpgrade_WireDivide*)_NativeInstance)->SetFixSmallCurveTool(Handle(::ShapeUpgrade_FixSmallCurves)(FixSmallCurvesTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(FixSmallCurvesTool);
}

Macad::Occt::ShapeUpgrade_FixSmallCurves^ Macad::Occt::ShapeUpgrade_WireDivide::GetFixSmallCurveTool()
{
    Handle(::ShapeUpgrade_FixSmallCurves) _result = ((::ShapeUpgrade_WireDivide*)_NativeInstance)->GetFixSmallCurveTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_FixSmallCurves::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_WireDivide^ Macad::Occt::ShapeUpgrade_WireDivide::CreateDowncasted(::ShapeUpgrade_WireDivide* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_WireDivide( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_FaceDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_FaceDivide::ShapeUpgrade_FaceDivide()
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FaceDivide();
}

Macad::Occt::ShapeUpgrade_FaceDivide::ShapeUpgrade_FaceDivide(Macad::Occt::TopoDS_Face^ F)
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FaceDivide(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(F);
}

void Macad::Occt::ShapeUpgrade_FaceDivide::Init(Macad::Occt::TopoDS_Face^ F)
{
    ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->Init(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

void Macad::Occt::ShapeUpgrade_FaceDivide::SetSurfaceSegmentMode(bool Segment)
{
    ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SetSurfaceSegmentMode(Segment);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_FaceDivide::Perform(double theArea)
{
    bool _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->Perform(theArea);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_FaceDivide::Perform()
{
    bool _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->Perform(0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_FaceDivide::SplitSurface(double theArea)
{
    bool _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SplitSurface(theArea);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_FaceDivide::SplitSurface()
{
    bool _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SplitSurface(0.);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_FaceDivide::SplitCurves()
{
    bool _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SplitCurves();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_FaceDivide::Result()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->Result();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_FaceDivide::SetSplitSurfaceTool(Macad::Occt::ShapeUpgrade_SplitSurface^ splitSurfaceTool)
{
    ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SetSplitSurfaceTool(Handle(::ShapeUpgrade_SplitSurface)(splitSurfaceTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitSurfaceTool);
}

void Macad::Occt::ShapeUpgrade_FaceDivide::SetWireDivideTool(Macad::Occt::ShapeUpgrade_WireDivide^ wireDivideTool)
{
    ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->SetWireDivideTool(Handle(::ShapeUpgrade_WireDivide)(wireDivideTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(wireDivideTool);
}

Macad::Occt::ShapeUpgrade_SplitSurface^ Macad::Occt::ShapeUpgrade_FaceDivide::GetSplitSurfaceTool()
{
    Handle(::ShapeUpgrade_SplitSurface) _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->GetSplitSurfaceTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_SplitSurface::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_WireDivide^ Macad::Occt::ShapeUpgrade_FaceDivide::GetWireDivideTool()
{
    Handle(::ShapeUpgrade_WireDivide) _result = ((::ShapeUpgrade_FaceDivide*)_NativeInstance)->GetWireDivideTool();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeUpgrade_WireDivide::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_FaceDivide^ Macad::Occt::ShapeUpgrade_FaceDivide::CreateDowncasted(::ShapeUpgrade_FaceDivide* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_ClosedFaceDivide)))
        return Macad::Occt::ShapeUpgrade_ClosedFaceDivide::CreateDowncasted((::ShapeUpgrade_ClosedFaceDivide*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_FaceDivideArea)))
        return Macad::Occt::ShapeUpgrade_FaceDivideArea::CreateDowncasted((::ShapeUpgrade_FaceDivideArea*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_FaceDivide( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ClosedFaceDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ClosedFaceDivide::ShapeUpgrade_ClosedFaceDivide()
    : Macad::Occt::ShapeUpgrade_FaceDivide(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ClosedFaceDivide();
}

Macad::Occt::ShapeUpgrade_ClosedFaceDivide::ShapeUpgrade_ClosedFaceDivide(Macad::Occt::TopoDS_Face^ F)
    : Macad::Occt::ShapeUpgrade_FaceDivide(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ClosedFaceDivide(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(F);
}

bool Macad::Occt::ShapeUpgrade_ClosedFaceDivide::SplitSurface(double theArea)
{
    bool _result = ((::ShapeUpgrade_ClosedFaceDivide*)_NativeInstance)->SplitSurface(theArea);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_ClosedFaceDivide::SplitSurface()
{
    bool _result = ((::ShapeUpgrade_ClosedFaceDivide*)_NativeInstance)->SplitSurface(0.);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ClosedFaceDivide::SetNbSplitPoints(int num)
{
    ((::ShapeUpgrade_ClosedFaceDivide*)_NativeInstance)->SetNbSplitPoints(num);
    System::GC::KeepAlive(this);
}

int Macad::Occt::ShapeUpgrade_ClosedFaceDivide::GetNbSplitPoints()
{
    int _result = ((::ShapeUpgrade_ClosedFaceDivide*)_NativeInstance)->GetNbSplitPoints();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeUpgrade_ClosedFaceDivide^ Macad::Occt::ShapeUpgrade_ClosedFaceDivide::CreateDowncasted(::ShapeUpgrade_ClosedFaceDivide* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_ClosedFaceDivide( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitCurve3d
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitCurve3d::ShapeUpgrade_SplitCurve3d()
    : Macad::Occt::ShapeUpgrade_SplitCurve(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitCurve3d();
}

void Macad::Occt::ShapeUpgrade_SplitCurve3d::Init(Macad::Occt::Geom_Curve^ C)
{
    ((::ShapeUpgrade_SplitCurve3d*)_NativeInstance)->Init(Handle(::Geom_Curve)(C->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::ShapeUpgrade_SplitCurve3d::Init(Macad::Occt::Geom_Curve^ C, double First, double Last)
{
    ((::ShapeUpgrade_SplitCurve3d*)_NativeInstance)->Init(Handle(::Geom_Curve)(C->NativeInstance), First, Last);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(C);
}

void Macad::Occt::ShapeUpgrade_SplitCurve3d::Build(bool Segment)
{
    ((::ShapeUpgrade_SplitCurve3d*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitCurve3d^ Macad::Occt::ShapeUpgrade_SplitCurve3d::CreateDowncasted(::ShapeUpgrade_SplitCurve3d* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_ConvertCurve3dToBezier)))
        return Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::CreateDowncasted((::ShapeUpgrade_ConvertCurve3dToBezier*)instance);
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_SplitCurve3dContinuity)))
        return Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::CreateDowncasted((::ShapeUpgrade_SplitCurve3dContinuity*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_SplitCurve3d( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ConvertCurve2dToBezier
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::ShapeUpgrade_ConvertCurve2dToBezier()
    : Macad::Occt::ShapeUpgrade_SplitCurve2d(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ConvertCurve2dToBezier();
}

void Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::Compute()
{
    ((::ShapeUpgrade_ConvertCurve2dToBezier*)_NativeInstance)->Compute();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::Build(bool Segment)
{
    ((::ShapeUpgrade_ConvertCurve2dToBezier*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::SplitParams()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_ConvertCurve2dToBezier*)_NativeInstance)->SplitParams();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier^ Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier::CreateDowncasted(::ShapeUpgrade_ConvertCurve2dToBezier* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_ConvertCurve2dToBezier( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ConvertCurve3dToBezier
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::ShapeUpgrade_ConvertCurve3dToBezier()
    : Macad::Occt::ShapeUpgrade_SplitCurve3d(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ConvertCurve3dToBezier();
}

void Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::SetLineMode(bool mode)
{
    ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->SetLineMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::GetLineMode()
{
    bool _result = ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->GetLineMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::SetCircleMode(bool mode)
{
    ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->SetCircleMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::GetCircleMode()
{
    bool _result = ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->GetCircleMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::SetConicMode(bool mode)
{
    ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->SetConicMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::GetConicMode()
{
    bool _result = ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->GetConicMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::Compute()
{
    ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->Compute();
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::Build(bool Segment)
{
    ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::TColStd_HSequenceOfReal^ Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::SplitParams()
{
    Handle(::TColStd_HSequenceOfReal) _result = ((::ShapeUpgrade_ConvertCurve3dToBezier*)_NativeInstance)->SplitParams();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TColStd_HSequenceOfReal::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier^ Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier::CreateDowncasted(::ShapeUpgrade_ConvertCurve3dToBezier* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_ConvertCurve3dToBezier( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ConvertSurfaceToBezierBasis
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::ShapeUpgrade_ConvertSurfaceToBezierBasis()
    : Macad::Occt::ShapeUpgrade_SplitSurface(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_ConvertSurfaceToBezierBasis();
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::Build(bool Segment)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->Build(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::Compute(bool Segment)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->Compute(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::SetPlaneMode(bool mode)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->SetPlaneMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::GetPlaneMode()
{
    bool _result = ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->GetPlaneMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::SetRevolutionMode(bool mode)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->SetRevolutionMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::GetRevolutionMode()
{
    bool _result = ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->GetRevolutionMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::SetExtrusionMode(bool mode)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->SetExtrusionMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::GetExtrusionMode()
{
    bool _result = ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->GetExtrusionMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::SetBSplineMode(bool mode)
{
    ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->SetBSplineMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::GetBSplineMode()
{
    bool _result = ((::ShapeUpgrade_ConvertSurfaceToBezierBasis*)_NativeInstance)->GetBSplineMode();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis^ Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis::CreateDowncasted(::ShapeUpgrade_ConvertSurfaceToBezierBasis* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_ConvertSurfaceToBezierBasis( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_FaceDivideArea
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_FaceDivideArea::ShapeUpgrade_FaceDivideArea()
    : Macad::Occt::ShapeUpgrade_FaceDivide(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FaceDivideArea();
}

Macad::Occt::ShapeUpgrade_FaceDivideArea::ShapeUpgrade_FaceDivideArea(Macad::Occt::TopoDS_Face^ F)
    : Macad::Occt::ShapeUpgrade_FaceDivide(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FaceDivideArea(*(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(F);
}

bool Macad::Occt::ShapeUpgrade_FaceDivideArea::Perform(double theArea)
{
    bool _result = ((::ShapeUpgrade_FaceDivideArea*)_NativeInstance)->Perform(theArea);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_FaceDivideArea::Perform()
{
    bool _result = ((::ShapeUpgrade_FaceDivideArea*)_NativeInstance)->Perform(0.);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_FaceDivideArea::SetNumbersUVSplits(int theNbUsplits, int theNbVsplits)
{
    ((::ShapeUpgrade_FaceDivideArea*)_NativeInstance)->SetNumbersUVSplits(theNbUsplits, theNbVsplits);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_FaceDivideArea::SetSplittingByNumber(bool theIsSplittingByNumber)
{
    ((::ShapeUpgrade_FaceDivideArea*)_NativeInstance)->SetSplittingByNumber(theIsSplittingByNumber);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_FaceDivideArea^ Macad::Occt::ShapeUpgrade_FaceDivideArea::CreateDowncasted(::ShapeUpgrade_FaceDivideArea* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_FaceDivideArea( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_FixSmallCurves
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_FixSmallCurves::ShapeUpgrade_FixSmallCurves()
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FixSmallCurves();
}

void Macad::Occt::ShapeUpgrade_FixSmallCurves::Init(Macad::Occt::TopoDS_Edge^ theEdge, Macad::Occt::TopoDS_Face^ theFace)
{
    ((::ShapeUpgrade_FixSmallCurves*)_NativeInstance)->Init(*(::TopoDS_Edge*)theEdge->NativeInstance, *(::TopoDS_Face*)theFace->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theEdge);
    System::GC::KeepAlive(theFace);
}

bool Macad::Occt::ShapeUpgrade_FixSmallCurves::Approx(Macad::Occt::Geom_Curve^ Curve3d, Macad::Occt::Geom2d_Curve^ Curve2d, Macad::Occt::Geom2d_Curve^ Curve2dR, double% First, double% Last)
{
    Handle(::Geom_Curve) h_Curve3d = Curve3d->NativeInstance;
    Handle(::Geom2d_Curve) h_Curve2d = Curve2d->NativeInstance;
    Handle(::Geom2d_Curve) h_Curve2dR = Curve2dR->NativeInstance;
    pin_ptr<double> pp_First = &First;
    pin_ptr<double> pp_Last = &Last;
    bool _result = ((::ShapeUpgrade_FixSmallCurves*)_NativeInstance)->Approx(h_Curve3d, h_Curve2d, h_Curve2dR, *(double*)pp_First, *(double*)pp_Last);
    Curve3d->NativeInstance = h_Curve3d.get();
    Curve2d->NativeInstance = h_Curve2d.get();
    Curve2dR->NativeInstance = h_Curve2dR.get();
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Curve3d);
    System::GC::KeepAlive(Curve2d);
    System::GC::KeepAlive(Curve2dR);
    return _result;
}

void Macad::Occt::ShapeUpgrade_FixSmallCurves::SetSplitCurve3dTool(Macad::Occt::ShapeUpgrade_SplitCurve3d^ splitCurve3dTool)
{
    ((::ShapeUpgrade_FixSmallCurves*)_NativeInstance)->SetSplitCurve3dTool(Handle(::ShapeUpgrade_SplitCurve3d)(splitCurve3dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve3dTool);
}

void Macad::Occt::ShapeUpgrade_FixSmallCurves::SetSplitCurve2dTool(Macad::Occt::ShapeUpgrade_SplitCurve2d^ splitCurve2dTool)
{
    ((::ShapeUpgrade_FixSmallCurves*)_NativeInstance)->SetSplitCurve2dTool(Handle(::ShapeUpgrade_SplitCurve2d)(splitCurve2dTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitCurve2dTool);
}

Macad::Occt::ShapeUpgrade_FixSmallCurves^ Macad::Occt::ShapeUpgrade_FixSmallCurves::CreateDowncasted(::ShapeUpgrade_FixSmallCurves* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::ShapeUpgrade_FixSmallBezierCurves)))
        return Macad::Occt::ShapeUpgrade_FixSmallBezierCurves::CreateDowncasted((::ShapeUpgrade_FixSmallBezierCurves*)instance);
    
    return gcnew Macad::Occt::ShapeUpgrade_FixSmallCurves( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_FixSmallBezierCurves
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_FixSmallBezierCurves::ShapeUpgrade_FixSmallBezierCurves()
    : Macad::Occt::ShapeUpgrade_FixSmallCurves(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_FixSmallBezierCurves();
}

bool Macad::Occt::ShapeUpgrade_FixSmallBezierCurves::Approx(Macad::Occt::Geom_Curve^ Curve3d, Macad::Occt::Geom2d_Curve^ Curve2d, Macad::Occt::Geom2d_Curve^ Curve2dR, double% First, double% Last)
{
    Handle(::Geom_Curve) h_Curve3d = Curve3d->NativeInstance;
    Handle(::Geom2d_Curve) h_Curve2d = Curve2d->NativeInstance;
    Handle(::Geom2d_Curve) h_Curve2dR = Curve2dR->NativeInstance;
    pin_ptr<double> pp_First = &First;
    pin_ptr<double> pp_Last = &Last;
    bool _result = ((::ShapeUpgrade_FixSmallBezierCurves*)_NativeInstance)->Approx(h_Curve3d, h_Curve2d, h_Curve2dR, *(double*)pp_First, *(double*)pp_Last);
    Curve3d->NativeInstance = h_Curve3d.get();
    Curve2d->NativeInstance = h_Curve2d.get();
    Curve2dR->NativeInstance = h_Curve2dR.get();
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Curve3d);
    System::GC::KeepAlive(Curve2d);
    System::GC::KeepAlive(Curve2dR);
    return _result;
}

Macad::Occt::ShapeUpgrade_FixSmallBezierCurves^ Macad::Occt::ShapeUpgrade_FixSmallBezierCurves::CreateDowncasted(::ShapeUpgrade_FixSmallBezierCurves* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_FixSmallBezierCurves( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_RemoveInternalWires
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_RemoveInternalWires::ShapeUpgrade_RemoveInternalWires()
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_RemoveInternalWires();
}

Macad::Occt::ShapeUpgrade_RemoveInternalWires::ShapeUpgrade_RemoveInternalWires(Macad::Occt::TopoDS_Shape^ theShape)
    : Macad::Occt::ShapeUpgrade_Tool(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_RemoveInternalWires(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(theShape);
}

void Macad::Occt::ShapeUpgrade_RemoveInternalWires::Init(Macad::Occt::TopoDS_Shape^ theShape)
{
    ((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->Init(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
}

bool Macad::Occt::ShapeUpgrade_RemoveInternalWires::Perform()
{
    bool _result = ((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->Perform();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_RemoveInternalWires::Perform(Macad::Occt::TopTools_SequenceOfShape^ theSeqShapes)
{
    bool _result = ((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->Perform(*(::TopTools_SequenceOfShape*)theSeqShapes->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSeqShapes);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_RemoveInternalWires::GetResult()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->GetResult();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::ShapeUpgrade_RemoveInternalWires::RemovedFaces()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->RemovedFaces();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_SequenceOfShape^ Macad::Occt::ShapeUpgrade_RemoveInternalWires::RemovedWires()
{
    ::TopTools_SequenceOfShape* _result = new ::TopTools_SequenceOfShape();
    *_result = (::TopTools_SequenceOfShape)((::ShapeUpgrade_RemoveInternalWires*)_NativeInstance)->RemovedWires();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_SequenceOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_RemoveInternalWires^ Macad::Occt::ShapeUpgrade_RemoveInternalWires::CreateDowncasted(::ShapeUpgrade_RemoveInternalWires* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_RemoveInternalWires( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_RemoveLocations
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_RemoveLocations::ShapeUpgrade_RemoveLocations()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_RemoveLocations();
}

bool Macad::Occt::ShapeUpgrade_RemoveLocations::Remove(Macad::Occt::TopoDS_Shape^ theShape)
{
    bool _result = ((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->Remove(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_RemoveLocations::GetResult()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->GetResult();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_RemoveLocations::SetRemoveLevel(Macad::Occt::TopAbs_ShapeEnum theLevel)
{
    ((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->SetRemoveLevel((::TopAbs_ShapeEnum)theLevel);
    System::GC::KeepAlive(this);
}

Macad::Occt::TopAbs_ShapeEnum Macad::Occt::ShapeUpgrade_RemoveLocations::RemoveLevel()
{
    ::TopAbs_ShapeEnum _result = ((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->RemoveLevel();
    auto _return = (Macad::Occt::TopAbs_ShapeEnum)_result;
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_RemoveLocations::ModifiedShape(Macad::Occt::TopoDS_Shape^ theInitShape)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->ModifiedShape(*(::TopoDS_Shape*)theInitShape->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theInitShape);
    return _return;
}

Macad::Occt::TopTools_DataMapOfShapeShape^ Macad::Occt::ShapeUpgrade_RemoveLocations::GetModifiedShapesMap()
{
    ::TopTools_DataMapOfShapeShape* _result = new ::TopTools_DataMapOfShapeShape();
    *_result = (::TopTools_DataMapOfShapeShape)((::ShapeUpgrade_RemoveLocations*)_NativeInstance)->GetModifiedShapesMap();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_DataMapOfShapeShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_RemoveLocations^ Macad::Occt::ShapeUpgrade_RemoveLocations::CreateDowncasted(::ShapeUpgrade_RemoveLocations* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_RemoveLocations( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivide
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivide::ShapeUpgrade_ShapeDivide()
    : Macad::Occt::BaseClass<::ShapeUpgrade_ShapeDivide>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivide();
}

Macad::Occt::ShapeUpgrade_ShapeDivide::ShapeUpgrade_ShapeDivide(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::BaseClass<::ShapeUpgrade_ShapeDivide>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivide(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::Init(Macad::Occt::TopoDS_Shape^ S)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->Init(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetPrecision(double Prec)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetPrecision(Prec);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetMaxTolerance(double maxtol)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetMaxTolerance(maxtol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetMinTolerance(double mintol)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetMinTolerance(mintol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetSurfaceSegmentMode(bool Segment)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetSurfaceSegmentMode(Segment);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeDivide::Perform(bool newContext)
{
    bool _result = ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->Perform(newContext);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_ShapeDivide::Perform()
{
    bool _result = ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->Perform(true);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_ShapeDivide::Result()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->Result();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeBuild_ReShape^ Macad::Occt::ShapeUpgrade_ShapeDivide::GetContext()
{
    Handle(::ShapeBuild_ReShape) _result = ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->GetContext();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::ShapeBuild_ReShape::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetContext(Macad::Occt::ShapeBuild_ReShape^ context)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetContext(Handle(::ShapeBuild_ReShape)(context->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(context);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetSplitFaceTool(Macad::Occt::ShapeUpgrade_FaceDivide^ splitFaceTool)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetSplitFaceTool(Handle(::ShapeUpgrade_FaceDivide)(splitFaceTool->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(splitFaceTool);
}

void Macad::Occt::ShapeUpgrade_ShapeDivide::SetEdgeMode(int aEdgeMode)
{
    ((::ShapeUpgrade_ShapeDivide*)_NativeInstance)->SetEdgeMode(aEdgeMode);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeConvertToBezier
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::ShapeUpgrade_ShapeConvertToBezier()
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeConvertToBezier();
}

Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::ShapeUpgrade_ShapeConvertToBezier(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeConvertToBezier(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Set2dConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Set2dConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Get2dConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Get2dConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Set3dConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Set3dConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Get3dConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Get3dConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::SetSurfaceConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->SetSurfaceConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::GetSurfaceConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->GetSurfaceConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Set3dLineConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Set3dLineConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Get3dLineConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Get3dLineConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Set3dCircleConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Set3dCircleConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Get3dCircleConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Get3dCircleConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Set3dConicConversion(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Set3dConicConversion(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Get3dConicConversion()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Get3dConicConversion();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::SetPlaneMode(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->SetPlaneMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::GetPlaneMode()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->GetPlaneMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::SetRevolutionMode(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->SetRevolutionMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::GetRevolutionMode()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->GetRevolutionMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::SetExtrusionMode(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->SetExtrusionMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::GetExtrusionMode()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->GetExtrusionMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::SetBSplineMode(bool mode)
{
    ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->SetBSplineMode(mode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::GetBSplineMode()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->GetBSplineMode();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Perform(bool newContext)
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Perform(newContext);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::ShapeUpgrade_ShapeConvertToBezier::Perform()
{
    bool _result = ((::ShapeUpgrade_ShapeConvertToBezier*)_NativeInstance)->Perform(true);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivideAngle
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivideAngle::ShapeUpgrade_ShapeDivideAngle(double MaxAngle)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideAngle(MaxAngle);
}

Macad::Occt::ShapeUpgrade_ShapeDivideAngle::ShapeUpgrade_ShapeDivideAngle(double MaxAngle, Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideAngle(MaxAngle, *(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideAngle::InitTool(double MaxAngle)
{
    ((::ShapeUpgrade_ShapeDivideAngle*)_NativeInstance)->InitTool(MaxAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideAngle::SetMaxAngle(double MaxAngle)
{
    ((::ShapeUpgrade_ShapeDivideAngle*)_NativeInstance)->SetMaxAngle(MaxAngle);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeUpgrade_ShapeDivideAngle::MaxAngle()
{
    double _result = ((::ShapeUpgrade_ShapeDivideAngle*)_NativeInstance)->MaxAngle();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivideArea
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivideArea::ShapeUpgrade_ShapeDivideArea()
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideArea();
}

Macad::Occt::ShapeUpgrade_ShapeDivideArea::ShapeUpgrade_ShapeDivideArea(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideArea(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideArea::SetNumbersUVSplits(int theNbUsplits, int theNbVsplits)
{
    ((::ShapeUpgrade_ShapeDivideArea*)_NativeInstance)->SetNumbersUVSplits(theNbUsplits, theNbVsplits);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideArea::SetSplittingByNumber(bool theIsSplittingByNumber)
{
    ((::ShapeUpgrade_ShapeDivideArea*)_NativeInstance)->SetSplittingByNumber(theIsSplittingByNumber);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivideClosed
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivideClosed::ShapeUpgrade_ShapeDivideClosed(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideClosed(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideClosed::SetNbSplitPoints(int num)
{
    ((::ShapeUpgrade_ShapeDivideClosed*)_NativeInstance)->SetNbSplitPoints(num);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivideClosedEdges
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivideClosedEdges::ShapeUpgrade_ShapeDivideClosedEdges(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideClosedEdges(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideClosedEdges::SetNbSplitPoints(int num)
{
    ((::ShapeUpgrade_ShapeDivideClosedEdges*)_NativeInstance)->SetNbSplitPoints(num);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShapeDivideContinuity
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::ShapeUpgrade_ShapeDivideContinuity()
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideContinuity();
}

Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::ShapeUpgrade_ShapeDivideContinuity(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::ShapeUpgrade_ShapeDivide(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShapeDivideContinuity(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetTolerance(double Tol)
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetTolerance(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetTolerance2d(double Tol)
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetTolerance2d(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetBoundaryCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetBoundaryCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetBoundaryCriterion()
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetBoundaryCriterion(GeomAbs_C1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetPCurveCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetPCurveCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetPCurveCriterion()
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetPCurveCriterion(GeomAbs_C1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetSurfaceCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetSurfaceCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_ShapeDivideContinuity::SetSurfaceCriterion()
{
    ((::ShapeUpgrade_ShapeDivideContinuity*)_NativeInstance)->SetSurfaceCriterion(GeomAbs_C1);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_ShellSewing
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_ShellSewing::ShapeUpgrade_ShellSewing()
    : Macad::Occt::BaseClass<::ShapeUpgrade_ShellSewing>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::ShapeUpgrade_ShellSewing();
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_ShellSewing::ApplySewing(Macad::Occt::TopoDS_Shape^ shape, double tol)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_ShellSewing*)_NativeInstance)->ApplySewing(*(::TopoDS_Shape*)shape->NativeInstance, tol);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_ShellSewing::ApplySewing(Macad::Occt::TopoDS_Shape^ shape)
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = ((::ShapeUpgrade_ShellSewing*)_NativeInstance)->ApplySewing(*(::TopoDS_Shape*)shape->NativeInstance, 0.);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(shape);
    return _return;
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitCurve2dContinuity
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::ShapeUpgrade_SplitCurve2dContinuity()
    : Macad::Occt::ShapeUpgrade_SplitCurve2d(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitCurve2dContinuity();
}

void Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::SetCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_SplitCurve2dContinuity*)_NativeInstance)->SetCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::SetTolerance(double Tol)
{
    ((::ShapeUpgrade_SplitCurve2dContinuity*)_NativeInstance)->SetTolerance(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::Compute()
{
    ((::ShapeUpgrade_SplitCurve2dContinuity*)_NativeInstance)->Compute();
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity^ Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity::CreateDowncasted(::ShapeUpgrade_SplitCurve2dContinuity* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_SplitCurve2dContinuity( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitCurve3dContinuity
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::ShapeUpgrade_SplitCurve3dContinuity()
    : Macad::Occt::ShapeUpgrade_SplitCurve3d(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitCurve3dContinuity();
}

void Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::SetCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_SplitCurve3dContinuity*)_NativeInstance)->SetCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::SetTolerance(double Tol)
{
    ((::ShapeUpgrade_SplitCurve3dContinuity*)_NativeInstance)->SetTolerance(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::Compute()
{
    ((::ShapeUpgrade_SplitCurve3dContinuity*)_NativeInstance)->Compute();
    System::GC::KeepAlive(this);
}

Macad::Occt::Geom_Curve^ Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::GetCurve()
{
    Handle(::Geom_Curve) _result = ((::ShapeUpgrade_SplitCurve3dContinuity*)_NativeInstance)->GetCurve();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom_Curve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity^ Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity::CreateDowncasted(::ShapeUpgrade_SplitCurve3dContinuity* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_SplitCurve3dContinuity( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitSurfaceAngle
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::ShapeUpgrade_SplitSurfaceAngle(double MaxAngle)
    : Macad::Occt::ShapeUpgrade_SplitSurface(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitSurfaceAngle(MaxAngle);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::SetMaxAngle(double MaxAngle)
{
    ((::ShapeUpgrade_SplitSurfaceAngle*)_NativeInstance)->SetMaxAngle(MaxAngle);
    System::GC::KeepAlive(this);
}

double Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::MaxAngle()
{
    double _result = ((::ShapeUpgrade_SplitSurfaceAngle*)_NativeInstance)->MaxAngle();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::Compute(bool Segment)
{
    ((::ShapeUpgrade_SplitSurfaceAngle*)_NativeInstance)->Compute(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitSurfaceAngle^ Macad::Occt::ShapeUpgrade_SplitSurfaceAngle::CreateDowncasted(::ShapeUpgrade_SplitSurfaceAngle* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_SplitSurfaceAngle( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitSurfaceArea
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitSurfaceArea::ShapeUpgrade_SplitSurfaceArea()
    : Macad::Occt::ShapeUpgrade_SplitSurface(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitSurfaceArea();
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceArea::SetSplittingIntoSquares(bool theIsSplittingIntoSquares)
{
    ((::ShapeUpgrade_SplitSurfaceArea*)_NativeInstance)->SetSplittingIntoSquares(theIsSplittingIntoSquares);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceArea::SetNumbersUVSplits(int theNbUsplits, int theNbVsplits)
{
    ((::ShapeUpgrade_SplitSurfaceArea*)_NativeInstance)->SetNumbersUVSplits(theNbUsplits, theNbVsplits);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceArea::Compute(bool Segment)
{
    ((::ShapeUpgrade_SplitSurfaceArea*)_NativeInstance)->Compute(Segment);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceArea::Compute()
{
    ((::ShapeUpgrade_SplitSurfaceArea*)_NativeInstance)->Compute(true);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitSurfaceArea^ Macad::Occt::ShapeUpgrade_SplitSurfaceArea::CreateDowncasted(::ShapeUpgrade_SplitSurfaceArea* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_SplitSurfaceArea( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_SplitSurfaceContinuity
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::ShapeUpgrade_SplitSurfaceContinuity()
    : Macad::Occt::ShapeUpgrade_SplitSurface(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_SplitSurfaceContinuity();
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::SetCriterion(Macad::Occt::GeomAbs_Shape Criterion)
{
    ((::ShapeUpgrade_SplitSurfaceContinuity*)_NativeInstance)->SetCriterion((::GeomAbs_Shape)Criterion);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::SetTolerance(double Tol)
{
    ((::ShapeUpgrade_SplitSurfaceContinuity*)_NativeInstance)->SetTolerance(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::Compute(bool Segment)
{
    ((::ShapeUpgrade_SplitSurfaceContinuity*)_NativeInstance)->Compute(Segment);
    System::GC::KeepAlive(this);
}

Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity^ Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity::CreateDowncasted(::ShapeUpgrade_SplitSurfaceContinuity* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_SplitSurfaceContinuity( instance );
}



//---------------------------------------------------------------------
//  Class  ShapeUpgrade_UnifySameDomain
//---------------------------------------------------------------------

Macad::Occt::ShapeUpgrade_UnifySameDomain::ShapeUpgrade_UnifySameDomain()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_UnifySameDomain();
}

Macad::Occt::ShapeUpgrade_UnifySameDomain::ShapeUpgrade_UnifySameDomain(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges, bool UnifyFaces, bool ConcatBSplines)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_UnifySameDomain(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, UnifyFaces, ConcatBSplines);
    System::GC::KeepAlive(aShape);
}

Macad::Occt::ShapeUpgrade_UnifySameDomain::ShapeUpgrade_UnifySameDomain(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges, bool UnifyFaces)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_UnifySameDomain(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, UnifyFaces, false);
    System::GC::KeepAlive(aShape);
}

Macad::Occt::ShapeUpgrade_UnifySameDomain::ShapeUpgrade_UnifySameDomain(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_UnifySameDomain(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, true, false);
    System::GC::KeepAlive(aShape);
}

Macad::Occt::ShapeUpgrade_UnifySameDomain::ShapeUpgrade_UnifySameDomain(Macad::Occt::TopoDS_Shape^ aShape)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::ShapeUpgrade_UnifySameDomain(*(::TopoDS_Shape*)aShape->NativeInstance, true, true, false);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::Initialize(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges, bool UnifyFaces, bool ConcatBSplines)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Initialize(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, UnifyFaces, ConcatBSplines);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::Initialize(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges, bool UnifyFaces)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Initialize(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, UnifyFaces, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::Initialize(Macad::Occt::TopoDS_Shape^ aShape, bool UnifyEdges)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Initialize(*(::TopoDS_Shape*)aShape->NativeInstance, UnifyEdges, true, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::Initialize(Macad::Occt::TopoDS_Shape^ aShape)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Initialize(*(::TopoDS_Shape*)aShape->NativeInstance, true, true, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::AllowInternalEdges(bool theValue)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->AllowInternalEdges(theValue);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::KeepShape(Macad::Occt::TopoDS_Shape^ theShape)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->KeepShape(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::KeepShapes(Macad::Occt::TopTools_MapOfShape^ theShapes)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->KeepShapes(*(::TopTools_MapOfShape*)theShapes->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShapes);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::SetSafeInputMode(bool theValue)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->SetSafeInputMode(theValue);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::SetLinearTolerance(double theValue)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->SetLinearTolerance(theValue);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::SetAngularTolerance(double theValue)
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->SetAngularTolerance(theValue);
    System::GC::KeepAlive(this);
}

void Macad::Occt::ShapeUpgrade_UnifySameDomain::Build()
{
    ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Build();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::ShapeUpgrade_UnifySameDomain::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::BRepTools_History^ Macad::Occt::ShapeUpgrade_UnifySameDomain::History()
{
    Handle(::BRepTools_History) _result = ((::ShapeUpgrade_UnifySameDomain*)_NativeInstance)->History();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::BRepTools_History::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::ShapeUpgrade_UnifySameDomain^ Macad::Occt::ShapeUpgrade_UnifySameDomain::CreateDowncasted(::ShapeUpgrade_UnifySameDomain* instance)
{
    return gcnew Macad::Occt::ShapeUpgrade_UnifySameDomain( instance );
}


