// Generated wrapper code for package BRepClass3d

#include "OcctPCH.h"
#include "BRepClass3d.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "Bnd.h"
#include "TopoDS.h"
#include "gp.h"
#include "TopAbs.h"
#include "BRepAdaptor.h"
#include "IntCurvesFace.h"
#include "TopTools.h"


//---------------------------------------------------------------------
//  Class  BRepClass3d_BndBoxTree
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_BndBoxTree::BRepClass3d_BndBoxTree()
    : Macad::Occt::BaseClass<::BRepClass3d_BndBoxTree>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_BndBoxTree();
}

Macad::Occt::BRepClass3d_BndBoxTree::BRepClass3d_BndBoxTree(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::BRepClass3d_BndBoxTree>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_BndBoxTree(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

bool Macad::Occt::BRepClass3d_BndBoxTree::Add(int theObj, Macad::Occt::Bnd_Box^ theBnd)
{
    pin_ptr<int> pp_theObj = &theObj;
    bool _result = ((::BRepClass3d_BndBoxTree*)_NativeInstance)->Add(*(int*)pp_theObj, *(::Bnd_Box*)theBnd->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBnd);
    return _result;
}

void Macad::Occt::BRepClass3d_BndBoxTree::Clear(Macad::Occt::NCollection_BaseAllocator^ aNewAlloc)
{
    ((::BRepClass3d_BndBoxTree*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(aNewAlloc->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aNewAlloc);
}

void Macad::Occt::BRepClass3d_BndBoxTree::Clear()
{
    ((::BRepClass3d_BndBoxTree*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepClass3d_BndBoxTree::IsEmpty()
{
    bool _result = ((::BRepClass3d_BndBoxTree*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::NCollection_BaseAllocator^ Macad::Occt::BRepClass3d_BndBoxTree::Allocator()
{
    Handle(::NCollection_BaseAllocator) _result = ((::BRepClass3d_BndBoxTree*)_NativeInstance)->Allocator();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::NCollection_BaseAllocator::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_MapOfInter
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_MapOfInter::BRepClass3d_MapOfInter()
    : Macad::Occt::BaseClass<::BRepClass3d_MapOfInter>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_MapOfInter();
}

Macad::Occt::BRepClass3d_MapOfInter::BRepClass3d_MapOfInter(int theNbBuckets, Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::BRepClass3d_MapOfInter>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_MapOfInter(theNbBuckets, Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

Macad::Occt::BRepClass3d_MapOfInter::BRepClass3d_MapOfInter(int theNbBuckets)
    : Macad::Occt::BaseClass<::BRepClass3d_MapOfInter>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_MapOfInter(theNbBuckets, 0L);
}

void Macad::Occt::BRepClass3d_MapOfInter::Exchange(Macad::Occt::BRepClass3d_MapOfInter^ theOther)
{
    ((::BRepClass3d_MapOfInter*)_NativeInstance)->Exchange(*(::BRepClass3d_MapOfInter*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

Macad::Occt::BRepClass3d_MapOfInter^ Macad::Occt::BRepClass3d_MapOfInter::Assign(Macad::Occt::BRepClass3d_MapOfInter^ theOther)
{
    ::BRepClass3d_MapOfInter* _result = new ::BRepClass3d_MapOfInter();
    *_result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Assign(*(::BRepClass3d_MapOfInter*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepClass3d_MapOfInter(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::BRepClass3d_MapOfInter::ReSize(int N)
{
    ((::BRepClass3d_MapOfInter*)_NativeInstance)->ReSize(N);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepClass3d_MapOfInter::Bind(Macad::Occt::TopoDS_Shape^ theKey, System::IntPtr theItem)
{
    void* _theItem = theItem.ToPointer();
    bool _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Bind(*(::TopoDS_Shape*)theKey->NativeInstance, _theItem);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::Bound(Macad::Occt::TopoDS_Shape^ theKey, System::IntPtr theItem)
{
    void* _theItem = theItem.ToPointer();
    void* _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Bound(*(::TopoDS_Shape*)theKey->NativeInstance, _theItem);
    auto _return = System::IntPtr(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

bool Macad::Occt::BRepClass3d_MapOfInter::IsBound(Macad::Occt::TopoDS_Shape^ theKey)
{
    bool _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->IsBound(*(::TopoDS_Shape*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

bool Macad::Occt::BRepClass3d_MapOfInter::UnBind(Macad::Occt::TopoDS_Shape^ theKey)
{
    bool _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->UnBind(*(::TopoDS_Shape*)theKey->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _result;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::Seek(Macad::Occt::TopoDS_Shape^ theKey)
{
    const void* _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Seek(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = System::IntPtr((void*)_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::Find(Macad::Occt::TopoDS_Shape^ theKey)
{
    const void* _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Find(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = System::IntPtr((void*)_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::ChangeSeek(Macad::Occt::TopoDS_Shape^ theKey)
{
    void* _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->ChangeSeek(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = System::IntPtr(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::ChangeFind(Macad::Occt::TopoDS_Shape^ theKey)
{
    void* _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->ChangeFind(*(::TopoDS_Shape*)theKey->NativeInstance);
    auto _return = System::IntPtr(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theKey);
    return _return;
}

void Macad::Occt::BRepClass3d_MapOfInter::Clear(bool doReleaseMemory)
{
    ((::BRepClass3d_MapOfInter*)_NativeInstance)->Clear(doReleaseMemory);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepClass3d_MapOfInter::Clear()
{
    ((::BRepClass3d_MapOfInter*)_NativeInstance)->Clear(false);
    System::GC::KeepAlive(this);
}

int Macad::Occt::BRepClass3d_MapOfInter::Size()
{
    int _result = ((::BRepClass3d_MapOfInter*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_MapOfInter::Iterator
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_MapOfInter::Iterator::Iterator()
    : Macad::Occt::BaseClass<::BRepClass3d_MapOfInter::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_MapOfInter::Iterator();
}

bool Macad::Occt::BRepClass3d_MapOfInter::Iterator::More()
{
    bool _result = ((::BRepClass3d_MapOfInter::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepClass3d_MapOfInter::Iterator::Next()
{
    ((::BRepClass3d_MapOfInter::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::Iterator::Value()
{
    const void* _result = ((::BRepClass3d_MapOfInter::Iterator*)_NativeInstance)->Value();
    auto _return = System::IntPtr((void*)_result);
    System::GC::KeepAlive(this);
    return _return;
}

System::IntPtr Macad::Occt::BRepClass3d_MapOfInter::Iterator::ChangeValue()
{
    void* _result = ((::BRepClass3d_MapOfInter::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = System::IntPtr(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepClass3d_MapOfInter::Iterator::Key()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepClass3d_MapOfInter::Iterator*)_NativeInstance)->Key();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d::BRepClass3d()
    : Macad::Occt::BaseClass<::BRepClass3d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d();
}

Macad::Occt::TopoDS_Shell^ Macad::Occt::BRepClass3d::OuterShell(Macad::Occt::TopoDS_Solid^ S)
{
    ::TopoDS_Shell* _result = new ::TopoDS_Shell();
    *_result = ::BRepClass3d::OuterShell(*(::TopoDS_Solid*)S->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shell(_result);
    System::GC::KeepAlive(S);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_Intersector3d
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_Intersector3d::BRepClass3d_Intersector3d()
    : Macad::Occt::BaseClass<::BRepClass3d_Intersector3d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_Intersector3d();
}

void Macad::Occt::BRepClass3d_Intersector3d::Perform(Macad::Occt::gp_Lin^ L, double Prm, double Tol, Macad::Occt::TopoDS_Face^ F)
{
    ((::BRepClass3d_Intersector3d*)_NativeInstance)->Perform(*(::gp_Lin*)L->NativeInstance, Prm, Tol, *(::TopoDS_Face*)F->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    System::GC::KeepAlive(F);
}

bool Macad::Occt::BRepClass3d_Intersector3d::IsDone()
{
    bool _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepClass3d_Intersector3d::HasAPoint()
{
    bool _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->HasAPoint();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepClass3d_Intersector3d::UParameter()
{
    double _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->UParameter();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepClass3d_Intersector3d::VParameter()
{
    double _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->VParameter();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::BRepClass3d_Intersector3d::WParameter()
{
    double _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->WParameter();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Pnt Macad::Occt::BRepClass3d_Intersector3d::Pnt()
{
    ::gp_Pnt _nativeResult = ((::BRepClass3d_Intersector3d*)_NativeInstance)->Pnt();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopAbs_State Macad::Occt::BRepClass3d_Intersector3d::State()
{
    ::TopAbs_State _result = ((::BRepClass3d_Intersector3d*)_NativeInstance)->State();
    auto _return = (Macad::Occt::TopAbs_State)_result;
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Face^ Macad::Occt::BRepClass3d_Intersector3d::Face()
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = (::TopoDS_Face)((::BRepClass3d_Intersector3d*)_NativeInstance)->Face();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_SolidExplorer
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_SolidExplorer::BRepClass3d_SolidExplorer()
    : Macad::Occt::BaseClass<::BRepClass3d_SolidExplorer>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SolidExplorer();
}

Macad::Occt::BRepClass3d_SolidExplorer::BRepClass3d_SolidExplorer(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::BaseClass<::BRepClass3d_SolidExplorer>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SolidExplorer(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepClass3d_SolidExplorer::InitShape(Macad::Occt::TopoDS_Shape^ S)
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->InitShape(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

bool Macad::Occt::BRepClass3d_SolidExplorer::Reject(Macad::Occt::Pnt P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->Reject(*(gp_Pnt*)pp_P);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% Param)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_Param = &Param;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_Param);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v, double% Param)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    pin_ptr<double> pp_Param = &Param;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v, *(double*)pp_Param);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v, double% Param, Macad::Occt::Vec% theVecD1U, Macad::Occt::Vec% theVecD1V)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    pin_ptr<double> pp_Param = &Param;
    pin_ptr<Macad::Occt::Vec> pp_theVecD1U = &theVecD1U;
    pin_ptr<Macad::Occt::Vec> pp_theVecD1V = &theVecD1V;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v, *(double*)pp_Param, *(gp_Vec*)pp_theVecD1U, *(gp_Vec*)pp_theVecD1V);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::FindAPointInTheFace(Macad::Occt::TopoDS_Face^ F, double% u, double% v)
{
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    bool _result = ::BRepClass3d_SolidExplorer::FindAPointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(double*)pp_u, *(double*)pp_v);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::PointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v, double% Param, int% Index)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    pin_ptr<double> pp_Param = &Param;
    pin_ptr<int> pp_Index = &Index;
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->PointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v, *(double*)pp_Param, *(int*)pp_Index);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::PointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v, double% Param, int% Index, Macad::Occt::BRepAdaptor_Surface^ surf, double u1, double v1, double u2, double v2)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    pin_ptr<double> pp_Param = &Param;
    pin_ptr<int> pp_Index = &Index;
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->PointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v, *(double*)pp_Param, *(int*)pp_Index, Handle(::BRepAdaptor_Surface)(surf->NativeInstance), u1, v1, u2, v2);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(surf);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::PointInTheFace(Macad::Occt::TopoDS_Face^ F, Macad::Occt::Pnt% P, double% u, double% v, double% Param, int% Index, Macad::Occt::BRepAdaptor_Surface^ surf, double u1, double v1, double u2, double v2, Macad::Occt::Vec% theVecD1U, Macad::Occt::Vec% theVecD1V)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_u = &u;
    pin_ptr<double> pp_v = &v;
    pin_ptr<double> pp_Param = &Param;
    pin_ptr<int> pp_Index = &Index;
    pin_ptr<Macad::Occt::Vec> pp_theVecD1U = &theVecD1U;
    pin_ptr<Macad::Occt::Vec> pp_theVecD1V = &theVecD1V;
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->PointInTheFace(*(::TopoDS_Face*)F->NativeInstance, *(gp_Pnt*)pp_P, *(double*)pp_u, *(double*)pp_v, *(double*)pp_Param, *(int*)pp_Index, Handle(::BRepAdaptor_Surface)(surf->NativeInstance), u1, v1, u2, v2, *(gp_Vec*)pp_theVecD1U, *(gp_Vec*)pp_theVecD1V);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
    System::GC::KeepAlive(surf);
    return _result;
}

void Macad::Occt::BRepClass3d_SolidExplorer::InitShell()
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->InitShell();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepClass3d_SolidExplorer::MoreShell()
{
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->MoreShell();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepClass3d_SolidExplorer::NextShell()
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->NextShell();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shell^ Macad::Occt::BRepClass3d_SolidExplorer::CurrentShell()
{
    ::TopoDS_Shell* _result = new ::TopoDS_Shell();
    *_result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->CurrentShell();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shell(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::RejectShell(Macad::Occt::gp_Lin^ L)
{
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->RejectShell(*(::gp_Lin*)L->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    return _result;
}

void Macad::Occt::BRepClass3d_SolidExplorer::InitFace()
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->InitFace();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BRepClass3d_SolidExplorer::MoreFace()
{
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->MoreFace();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepClass3d_SolidExplorer::NextFace()
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->NextFace();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Face^ Macad::Occt::BRepClass3d_SolidExplorer::CurrentFace()
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->CurrentFace();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepClass3d_SolidExplorer::RejectFace(Macad::Occt::gp_Lin^ L)
{
    bool _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->RejectFace(*(::gp_Lin*)L->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    return _result;
}

int Macad::Occt::BRepClass3d_SolidExplorer::Segment(Macad::Occt::Pnt P, Macad::Occt::gp_Lin^ L, double% Par)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_Par = &Par;
    int _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->Segment(*(gp_Pnt*)pp_P, *(::gp_Lin*)L->NativeInstance, *(double*)pp_Par);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    return _result;
}

int Macad::Occt::BRepClass3d_SolidExplorer::OtherSegment(Macad::Occt::Pnt P, Macad::Occt::gp_Lin^ L, double% Par)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    pin_ptr<double> pp_Par = &Par;
    int _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->OtherSegment(*(gp_Pnt*)pp_P, *(::gp_Lin*)L->NativeInstance, *(double*)pp_Par);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
    return _result;
}

int Macad::Occt::BRepClass3d_SolidExplorer::GetFaceSegmentIndex()
{
    int _result = ((::BRepClass3d_SolidExplorer*)_NativeInstance)->GetFaceSegmentIndex();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BRepClass3d_SolidExplorer::DumpSegment(Macad::Occt::Pnt P, Macad::Occt::gp_Lin^ L, double Par, Macad::Occt::TopAbs_State S)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->DumpSegment(*(gp_Pnt*)pp_P, *(::gp_Lin*)L->NativeInstance, Par, (::TopAbs_State)S);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
}

Macad::Occt::Bnd_Box^ Macad::Occt::BRepClass3d_SolidExplorer::Box()
{
    ::Bnd_Box* _result = new ::Bnd_Box();
    *_result = (::Bnd_Box)((::BRepClass3d_SolidExplorer*)_NativeInstance)->Box();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Bnd_Box(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BRepClass3d_SolidExplorer::GetShape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BRepClass3d_SolidExplorer*)_NativeInstance)->GetShape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::IntCurvesFace_Intersector^ Macad::Occt::BRepClass3d_SolidExplorer::Intersector(Macad::Occt::TopoDS_Face^ F)
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::BRepClass3d_BndBoxTree^ Macad::Occt::BRepClass3d_SolidExplorer::GetTree()
{
    throw gcnew System::NotImplementedException();
}

Macad::Occt::TopTools_IndexedMapOfShape^ Macad::Occt::BRepClass3d_SolidExplorer::GetMapEV()
{
    ::TopTools_IndexedMapOfShape* _result = new ::TopTools_IndexedMapOfShape();
    *_result = (::TopTools_IndexedMapOfShape)((::BRepClass3d_SolidExplorer*)_NativeInstance)->GetMapEV();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_IndexedMapOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BRepClass3d_SolidExplorer::Destroy()
{
    ((::BRepClass3d_SolidExplorer*)_NativeInstance)->Destroy();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_SClassifier
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_SClassifier::BRepClass3d_SClassifier()
    : Macad::Occt::BaseClass<::BRepClass3d_SClassifier>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SClassifier();
}

Macad::Occt::BRepClass3d_SClassifier::BRepClass3d_SClassifier(Macad::Occt::BRepClass3d_SolidExplorer^ S, Macad::Occt::Pnt P, double Tol)
    : Macad::Occt::BaseClass<::BRepClass3d_SClassifier>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    _NativeInstance = new ::BRepClass3d_SClassifier(*(::BRepClass3d_SolidExplorer*)S->NativeInstance, *(gp_Pnt*)pp_P, Tol);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepClass3d_SClassifier::Perform(Macad::Occt::BRepClass3d_SolidExplorer^ S, Macad::Occt::Pnt P, double Tol)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::BRepClass3d_SClassifier*)_NativeInstance)->Perform(*(::BRepClass3d_SolidExplorer*)S->NativeInstance, *(gp_Pnt*)pp_P, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepClass3d_SClassifier::PerformInfinitePoint(Macad::Occt::BRepClass3d_SolidExplorer^ S, double Tol)
{
    ((::BRepClass3d_SClassifier*)_NativeInstance)->PerformInfinitePoint(*(::BRepClass3d_SolidExplorer*)S->NativeInstance, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

bool Macad::Occt::BRepClass3d_SClassifier::Rejected()
{
    bool _result = ((::BRepClass3d_SClassifier*)_NativeInstance)->Rejected();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopAbs_State Macad::Occt::BRepClass3d_SClassifier::State()
{
    ::TopAbs_State _result = ((::BRepClass3d_SClassifier*)_NativeInstance)->State();
    auto _return = (Macad::Occt::TopAbs_State)_result;
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::BRepClass3d_SClassifier::IsOnAFace()
{
    bool _result = ((::BRepClass3d_SClassifier*)_NativeInstance)->IsOnAFace();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TopoDS_Face^ Macad::Occt::BRepClass3d_SClassifier::Face()
{
    ::TopoDS_Face* _result = new ::TopoDS_Face();
    *_result = ((::BRepClass3d_SClassifier*)_NativeInstance)->Face();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Face(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_SolidClassifier
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_SolidClassifier::BRepClass3d_SolidClassifier()
    : Macad::Occt::BRepClass3d_SClassifier(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SolidClassifier();
}

Macad::Occt::BRepClass3d_SolidClassifier::BRepClass3d_SolidClassifier(Macad::Occt::TopoDS_Shape^ S)
    : Macad::Occt::BRepClass3d_SClassifier(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SolidClassifier(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(S);
}

Macad::Occt::BRepClass3d_SolidClassifier::BRepClass3d_SolidClassifier(Macad::Occt::TopoDS_Shape^ S, Macad::Occt::Pnt P, double Tol)
    : Macad::Occt::BRepClass3d_SClassifier(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    _NativeInstance = new ::BRepClass3d_SolidClassifier(*(::TopoDS_Shape*)S->NativeInstance, *(gp_Pnt*)pp_P, Tol);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepClass3d_SolidClassifier::Load(Macad::Occt::TopoDS_Shape^ S)
{
    ((::BRepClass3d_SolidClassifier*)_NativeInstance)->Load(*(::TopoDS_Shape*)S->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
}

void Macad::Occt::BRepClass3d_SolidClassifier::Perform(Macad::Occt::Pnt P, double Tol)
{
    pin_ptr<Macad::Occt::Pnt> pp_P = &P;
    ((::BRepClass3d_SolidClassifier*)_NativeInstance)->Perform(*(gp_Pnt*)pp_P, Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepClass3d_SolidClassifier::PerformInfinitePoint(double Tol)
{
    ((::BRepClass3d_SolidClassifier*)_NativeInstance)->PerformInfinitePoint(Tol);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BRepClass3d_SolidClassifier::Destroy()
{
    ((::BRepClass3d_SolidClassifier*)_NativeInstance)->Destroy();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BRepClass3d_SolidPassiveClassifier
//---------------------------------------------------------------------

Macad::Occt::BRepClass3d_SolidPassiveClassifier::BRepClass3d_SolidPassiveClassifier()
    : Macad::Occt::BaseClass<::BRepClass3d_SolidPassiveClassifier>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BRepClass3d_SolidPassiveClassifier();
}

void Macad::Occt::BRepClass3d_SolidPassiveClassifier::Reset(Macad::Occt::gp_Lin^ L, double P, double Tol)
{
    ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->Reset(*(::gp_Lin*)L->NativeInstance, P, Tol);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(L);
}

void Macad::Occt::BRepClass3d_SolidPassiveClassifier::Compare(Macad::Occt::TopoDS_Face^ F, Macad::Occt::TopAbs_Orientation Or)
{
    ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->Compare(*(::TopoDS_Face*)F->NativeInstance, (::TopAbs_Orientation)Or);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(F);
}

double Macad::Occt::BRepClass3d_SolidPassiveClassifier::Parameter()
{
    double _result = ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->Parameter();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BRepClass3d_SolidPassiveClassifier::HasIntersection()
{
    bool _result = ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->HasIntersection();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::BRepClass3d_Intersector3d^ Macad::Occt::BRepClass3d_SolidPassiveClassifier::Intersector()
{
    ::BRepClass3d_Intersector3d* _result = new ::BRepClass3d_Intersector3d();
    *_result = ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->Intersector();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::BRepClass3d_Intersector3d(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopAbs_State Macad::Occt::BRepClass3d_SolidPassiveClassifier::State()
{
    ::TopAbs_State _result = ((::BRepClass3d_SolidPassiveClassifier*)_NativeInstance)->State();
    auto _return = (Macad::Occt::TopAbs_State)_result;
    System::GC::KeepAlive(this);
    return _return;
}


