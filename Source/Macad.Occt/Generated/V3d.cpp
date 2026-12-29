// Generated wrapper code for package V3d

#include "OcctPCH.h"
#include "V3d.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "Graphic3d.h"
#include "Aspect.h"
#include "Quantity.h"
#include "Bnd.h"
#include "gp.h"
#include "Image.h"
#include "TCollection.h"
#include "TColStd.h"
#include "Prs3d.h"


//---------------------------------------------------------------------
//  Class  V3d_ListOfLight
//---------------------------------------------------------------------

Macad::Occt::V3d_ListOfLight::V3d_ListOfLight()
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfLight();
}

Macad::Occt::V3d_ListOfLight::V3d_ListOfLight(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfLight(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::V3d_ListOfLight::Size()
{
    int _result = ((::V3d_ListOfLight*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_ListOfLight^ Macad::Occt::V3d_ListOfLight::Assign(Macad::Occt::V3d_ListOfLight^ theOther)
{
    ::V3d_ListOfLight* _result = new ::V3d_ListOfLight();
    *_result = ((::V3d_ListOfLight*)_NativeInstance)->Assign(*(::V3d_ListOfLight*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfLight(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::V3d_ListOfLight::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::V3d_ListOfLight*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::V3d_ListOfLight::Clear()
{
    ((::V3d_ListOfLight*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::First()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->First();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::Last()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->Last();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::Append(Macad::Occt::Graphic3d_CLight^ theItem)
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->Append(Handle(::Graphic3d_CLight)(theItem->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::Prepend(Macad::Occt::Graphic3d_CLight^ theItem)
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->Prepend(Handle(::Graphic3d_CLight)(theItem->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

void Macad::Occt::V3d_ListOfLight::RemoveFirst()
{
    ((::V3d_ListOfLight*)_NativeInstance)->RemoveFirst();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_ListOfLight::Remove(Macad::Occt::V3d_ListOfLight::Iterator^ theIter)
{
    ((::V3d_ListOfLight*)_NativeInstance)->Remove(*(::V3d_ListOfLight::Iterator*)theIter->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theIter);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::InsertBefore(Macad::Occt::Graphic3d_CLight^ theItem, Macad::Occt::V3d_ListOfLight::Iterator^ theIter)
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->InsertBefore(Handle(::Graphic3d_CLight)(theItem->NativeInstance), *(::V3d_ListOfLight::Iterator*)theIter->NativeInstance);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::InsertAfter(Macad::Occt::Graphic3d_CLight^ theItem, Macad::Occt::V3d_ListOfLight::Iterator^ theIter)
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight*)_NativeInstance)->InsertAfter(Handle(::Graphic3d_CLight)(theItem->NativeInstance), *(::V3d_ListOfLight::Iterator*)theIter->NativeInstance);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

void Macad::Occt::V3d_ListOfLight::Reverse()
{
    ((::V3d_ListOfLight*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  V3d_ListOfLight::Iterator
//---------------------------------------------------------------------

Macad::Occt::V3d_ListOfLight::Iterator::Iterator()
    : Macad::Occt::BaseClass<::V3d_ListOfLight::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfLight::Iterator();
}

bool Macad::Occt::V3d_ListOfLight::Iterator::More()
{
    bool _result = ((::V3d_ListOfLight::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_ListOfLight::Iterator::Next()
{
    ((::V3d_ListOfLight::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::Iterator::Value()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight::Iterator*)_NativeInstance)->Value();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_ListOfLight::Iterator::ChangeValue()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_ListOfLight::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  V3d_ListOfView
//---------------------------------------------------------------------

Macad::Occt::V3d_ListOfView::V3d_ListOfView()
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfView();
}

Macad::Occt::V3d_ListOfView::V3d_ListOfView(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::NCollection_BaseList(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfView(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::V3d_ListOfView::Size()
{
    int _result = ((::V3d_ListOfView*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_ListOfView^ Macad::Occt::V3d_ListOfView::Assign(Macad::Occt::V3d_ListOfView^ theOther)
{
    ::V3d_ListOfView* _result = new ::V3d_ListOfView();
    *_result = ((::V3d_ListOfView*)_NativeInstance)->Assign(*(::V3d_ListOfView*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfView(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::V3d_ListOfView::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::V3d_ListOfView*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::V3d_ListOfView::Clear()
{
    ((::V3d_ListOfView*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::First()
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->First();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::Last()
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->Last();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::Append(Macad::Occt::V3d_View^ theItem)
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->Append(Handle(::V3d_View)(theItem->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::Prepend(Macad::Occt::V3d_View^ theItem)
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->Prepend(Handle(::V3d_View)(theItem->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    return _return;
}

void Macad::Occt::V3d_ListOfView::RemoveFirst()
{
    ((::V3d_ListOfView*)_NativeInstance)->RemoveFirst();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_ListOfView::Remove(Macad::Occt::V3d_ListOfView::Iterator^ theIter)
{
    ((::V3d_ListOfView*)_NativeInstance)->Remove(*(::V3d_ListOfView::Iterator*)theIter->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theIter);
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::InsertBefore(Macad::Occt::V3d_View^ theItem, Macad::Occt::V3d_ListOfView::Iterator^ theIter)
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->InsertBefore(Handle(::V3d_View)(theItem->NativeInstance), *(::V3d_ListOfView::Iterator*)theIter->NativeInstance);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::InsertAfter(Macad::Occt::V3d_View^ theItem, Macad::Occt::V3d_ListOfView::Iterator^ theIter)
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView*)_NativeInstance)->InsertAfter(Handle(::V3d_View)(theItem->NativeInstance), *(::V3d_ListOfView::Iterator*)theIter->NativeInstance);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
    System::GC::KeepAlive(theIter);
    return _return;
}

void Macad::Occt::V3d_ListOfView::Reverse()
{
    ((::V3d_ListOfView*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  V3d_ListOfView::Iterator
//---------------------------------------------------------------------

Macad::Occt::V3d_ListOfView::Iterator::Iterator()
    : Macad::Occt::BaseClass<::V3d_ListOfView::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ListOfView::Iterator();
}

bool Macad::Occt::V3d_ListOfView::Iterator::More()
{
    bool _result = ((::V3d_ListOfView::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_ListOfView::Iterator::Next()
{
    ((::V3d_ListOfView::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::Iterator::Value()
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView::Iterator*)_NativeInstance)->Value();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_ListOfView::Iterator::ChangeValue()
{
    Handle(::V3d_View) _result = ((::V3d_ListOfView::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  V3d_ImageDumpOptions
//---------------------------------------------------------------------

Macad::Occt::V3d_ImageDumpOptions::V3d_ImageDumpOptions()
    : Macad::Occt::BaseClass<::V3d_ImageDumpOptions>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d_ImageDumpOptions();
}



//---------------------------------------------------------------------
//  Class  V3d_View
//---------------------------------------------------------------------

Macad::Occt::V3d_View::V3d_View(Macad::Occt::V3d_Viewer^ theViewer, Macad::Occt::V3d_TypeOfView theType)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_View(Handle(::V3d_Viewer)(theViewer->NativeInstance), (::V3d_TypeOfView)theType);
    System::GC::KeepAlive(theViewer);
}

Macad::Occt::V3d_View::V3d_View(Macad::Occt::V3d_Viewer^ theViewer)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_View(Handle(::V3d_Viewer)(theViewer->NativeInstance), V3d_ORTHOGRAPHIC);
    System::GC::KeepAlive(theViewer);
}

Macad::Occt::V3d_View::V3d_View(Macad::Occt::V3d_Viewer^ theViewer, Macad::Occt::V3d_View^ theView)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_View(Handle(::V3d_Viewer)(theViewer->NativeInstance), Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(theViewer);
    System::GC::KeepAlive(theView);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::Aspect_Window^ theWindow, System::IntPtr theContext)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::Aspect_Window)(theWindow->NativeInstance), theContext.ToPointer());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theWindow);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::Aspect_Window^ theWindow)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::Aspect_Window)(theWindow->NativeInstance), nullptr);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theWindow);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::V3d_View^ theParentView, Macad::Occt::Graphic3d_Vec2d^ theSize, Macad::Occt::Aspect_TypeOfTriedronPosition theCorner, Macad::Occt::Graphic3d_Vec2d^ theOffset, Macad::Occt::Graphic3d_Vec2i^ theMargins)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::V3d_View)(theParentView->NativeInstance), *(::Graphic3d_Vec2d*)theSize->NativeInstance, (::Aspect_TypeOfTriedronPosition)theCorner, *(::Graphic3d_Vec2d*)theOffset->NativeInstance, *(::Graphic3d_Vec2i*)theMargins->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParentView);
    System::GC::KeepAlive(theSize);
    System::GC::KeepAlive(theOffset);
    System::GC::KeepAlive(theMargins);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::V3d_View^ theParentView, Macad::Occt::Graphic3d_Vec2d^ theSize, Macad::Occt::Aspect_TypeOfTriedronPosition theCorner, Macad::Occt::Graphic3d_Vec2d^ theOffset)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::V3d_View)(theParentView->NativeInstance), *(::Graphic3d_Vec2d*)theSize->NativeInstance, (::Aspect_TypeOfTriedronPosition)theCorner, *(::Graphic3d_Vec2d*)theOffset->NativeInstance, ::Graphic3d_Vec2i());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParentView);
    System::GC::KeepAlive(theSize);
    System::GC::KeepAlive(theOffset);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::V3d_View^ theParentView, Macad::Occt::Graphic3d_Vec2d^ theSize, Macad::Occt::Aspect_TypeOfTriedronPosition theCorner)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::V3d_View)(theParentView->NativeInstance), *(::Graphic3d_Vec2d*)theSize->NativeInstance, (::Aspect_TypeOfTriedronPosition)theCorner, ::Graphic3d_Vec2d(), ::Graphic3d_Vec2i());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParentView);
    System::GC::KeepAlive(theSize);
}

void Macad::Occt::V3d_View::SetWindow(Macad::Occt::V3d_View^ theParentView, Macad::Occt::Graphic3d_Vec2d^ theSize)
{
    ((::V3d_View*)_NativeInstance)->SetWindow(Handle(::V3d_View)(theParentView->NativeInstance), *(::Graphic3d_Vec2d*)theSize->NativeInstance, Aspect_TOTP_LEFT_UPPER, ::Graphic3d_Vec2d(), ::Graphic3d_Vec2i());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParentView);
    System::GC::KeepAlive(theSize);
}

void Macad::Occt::V3d_View::SetMagnify(Macad::Occt::Aspect_Window^ theWindow, Macad::Occt::V3d_View^ thePreviousView, int theX1, int theY1, int theX2, int theY2)
{
    ((::V3d_View*)_NativeInstance)->SetMagnify(Handle(::Aspect_Window)(theWindow->NativeInstance), Handle(::V3d_View)(thePreviousView->NativeInstance), theX1, theY1, theX2, theY2);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theWindow);
    System::GC::KeepAlive(thePreviousView);
}

void Macad::Occt::V3d_View::Remove()
{
    ((::V3d_View*)_NativeInstance)->Remove();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Update()
{
    ((::V3d_View*)_NativeInstance)->Update();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Redraw()
{
    ((::V3d_View*)_NativeInstance)->Redraw();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::RedrawImmediate()
{
    ((::V3d_View*)_NativeInstance)->RedrawImmediate();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Invalidate()
{
    ((::V3d_View*)_NativeInstance)->Invalidate();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::IsInvalidated()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsInvalidated();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::V3d_View::IsInvalidatedImmediate()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsInvalidatedImmediate();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::InvalidateImmediate()
{
    ((::V3d_View*)_NativeInstance)->InvalidateImmediate();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::MustBeResized()
{
    ((::V3d_View*)_NativeInstance)->MustBeResized();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::DoMapping()
{
    ((::V3d_View*)_NativeInstance)->DoMapping();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::IsEmpty()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::UpdateLights()
{
    ((::V3d_View*)_NativeInstance)->UpdateLights();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetAutoZFitMode(bool theIsOn, double theScaleFactor)
{
    ((::V3d_View*)_NativeInstance)->SetAutoZFitMode(theIsOn, theScaleFactor);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetAutoZFitMode(bool theIsOn)
{
    ((::V3d_View*)_NativeInstance)->SetAutoZFitMode(theIsOn, 1.);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::AutoZFitMode()
{
    bool _result = ((::V3d_View*)_NativeInstance)->AutoZFitMode();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::V3d_View::AutoZFitScaleFactor()
{
    double _result = ((::V3d_View*)_NativeInstance)->AutoZFitScaleFactor();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::AutoZFit()
{
    ((::V3d_View*)_NativeInstance)->AutoZFit();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ZFitAll(double theScaleFactor)
{
    ((::V3d_View*)_NativeInstance)->ZFitAll(theScaleFactor);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ZFitAll()
{
    ((::V3d_View*)_NativeInstance)->ZFitAll(1.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundColor(Macad::Occt::Quantity_TypeOfColor theType, double theV1, double theV2, double theV3)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundColor((::Quantity_TypeOfColor)theType, theV1, theV2, theV3);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundColor(Macad::Occt::Quantity_Color^ theColor)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundColor(*(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

void Macad::Occt::V3d_View::SetBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2, Macad::Occt::Aspect_GradientFillMethod theFillStyle, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance, (::Aspect_GradientFillMethod)theFillStyle, theToUpdate);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

void Macad::Occt::V3d_View::SetBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2, Macad::Occt::Aspect_GradientFillMethod theFillStyle)
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance, (::Aspect_GradientFillMethod)theFillStyle, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

void Macad::Occt::V3d_View::SetBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2)
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance, Aspect_GradientFillMethod_Horizontal, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

void Macad::Occt::V3d_View::SetBgGradientStyle(Macad::Occt::Aspect_GradientFillMethod theMethod, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientStyle((::Aspect_GradientFillMethod)theMethod, theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBgGradientStyle(Macad::Occt::Aspect_GradientFillMethod theMethod)
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientStyle((::Aspect_GradientFillMethod)theMethod, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBgGradientStyle()
{
    ((::V3d_View*)_NativeInstance)->SetBgGradientStyle(Aspect_GradientFillMethod_Horizontal, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundImage(System::String^ theFileName, Macad::Occt::Aspect_FillMethod theFillStyle, bool theToUpdate)
{
    const char* sz_theFileName = (char*)(void*)Marshal::StringToHGlobalAnsi(theFileName);
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(sz_theFileName, (::Aspect_FillMethod)theFillStyle, theToUpdate);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theFileName);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundImage(System::String^ theFileName, Macad::Occt::Aspect_FillMethod theFillStyle)
{
    const char* sz_theFileName = (char*)(void*)Marshal::StringToHGlobalAnsi(theFileName);
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(sz_theFileName, (::Aspect_FillMethod)theFillStyle, false);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theFileName);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundImage(System::String^ theFileName)
{
    const char* sz_theFileName = (char*)(void*)Marshal::StringToHGlobalAnsi(theFileName);
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(sz_theFileName, Aspect_FM_CENTERED, false);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theFileName);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundImage(Macad::Occt::Graphic3d_Texture2D^ theTexture, Macad::Occt::Aspect_FillMethod theFillStyle, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(Handle(::Graphic3d_Texture2D)(theTexture->NativeInstance), (::Aspect_FillMethod)theFillStyle, theToUpdate);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theTexture);
}

void Macad::Occt::V3d_View::SetBackgroundImage(Macad::Occt::Graphic3d_Texture2D^ theTexture, Macad::Occt::Aspect_FillMethod theFillStyle)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(Handle(::Graphic3d_Texture2D)(theTexture->NativeInstance), (::Aspect_FillMethod)theFillStyle, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theTexture);
}

void Macad::Occt::V3d_View::SetBackgroundImage(Macad::Occt::Graphic3d_Texture2D^ theTexture)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundImage(Handle(::Graphic3d_Texture2D)(theTexture->NativeInstance), Aspect_FM_CENTERED, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theTexture);
}

void Macad::Occt::V3d_View::SetBgImageStyle(Macad::Occt::Aspect_FillMethod theFillStyle, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetBgImageStyle((::Aspect_FillMethod)theFillStyle, theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBgImageStyle(Macad::Occt::Aspect_FillMethod theFillStyle)
{
    ((::V3d_View*)_NativeInstance)->SetBgImageStyle((::Aspect_FillMethod)theFillStyle, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackgroundCubeMap(Macad::Occt::Graphic3d_CubeMap^ theCubeMap, bool theToUpdatePBREnv, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundCubeMap(Handle(::Graphic3d_CubeMap)(theCubeMap->NativeInstance), theToUpdatePBREnv, theToUpdate);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCubeMap);
}

void Macad::Occt::V3d_View::SetBackgroundCubeMap(Macad::Occt::Graphic3d_CubeMap^ theCubeMap, bool theToUpdatePBREnv)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundCubeMap(Handle(::Graphic3d_CubeMap)(theCubeMap->NativeInstance), theToUpdatePBREnv, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCubeMap);
}

void Macad::Occt::V3d_View::SetBackgroundCubeMap(Macad::Occt::Graphic3d_CubeMap^ theCubeMap)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundCubeMap(Handle(::Graphic3d_CubeMap)(theCubeMap->NativeInstance), true, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCubeMap);
}

Macad::Occt::Aspect_SkydomeBackground^ Macad::Occt::V3d_View::BackgroundSkydome()
{
    ::Aspect_SkydomeBackground* _result = new ::Aspect_SkydomeBackground();
    *_result = (::Aspect_SkydomeBackground)((::V3d_View*)_NativeInstance)->BackgroundSkydome();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Aspect_SkydomeBackground(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::SetBackgroundSkydome(Macad::Occt::Aspect_SkydomeBackground^ theAspect, bool theToUpdatePBREnv)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundSkydome(*(::Aspect_SkydomeBackground*)theAspect->NativeInstance, theToUpdatePBREnv);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAspect);
}

void Macad::Occt::V3d_View::SetBackgroundSkydome(Macad::Occt::Aspect_SkydomeBackground^ theAspect)
{
    ((::V3d_View*)_NativeInstance)->SetBackgroundSkydome(*(::Aspect_SkydomeBackground*)theAspect->NativeInstance, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAspect);
}

bool Macad::Occt::V3d_View::IsImageBasedLighting()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsImageBasedLighting();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::SetImageBasedLighting(bool theToEnableIBL, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->SetImageBasedLighting(theToEnableIBL, theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetImageBasedLighting(bool theToEnableIBL)
{
    ((::V3d_View*)_NativeInstance)->SetImageBasedLighting(theToEnableIBL, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::GeneratePBREnvironment(bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->GeneratePBREnvironment(theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::GeneratePBREnvironment()
{
    ((::V3d_View*)_NativeInstance)->GeneratePBREnvironment(false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ClearPBREnvironment(bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->ClearPBREnvironment(theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ClearPBREnvironment()
{
    ((::V3d_View*)_NativeInstance)->ClearPBREnvironment(false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetTextureEnv(Macad::Occt::Graphic3d_TextureEnv^ theTexture)
{
    ((::V3d_View*)_NativeInstance)->SetTextureEnv(Handle(::Graphic3d_TextureEnv)(theTexture->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theTexture);
}

void Macad::Occt::V3d_View::SetAxis(double X, double Y, double Z, double Vx, double Vy, double Vz)
{
    ((::V3d_View*)_NativeInstance)->SetAxis(X, Y, Z, Vx, Vy, Vz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetVisualization(Macad::Occt::V3d_TypeOfVisualization theType)
{
    ((::V3d_View*)_NativeInstance)->SetVisualization((::V3d_TypeOfVisualization)theType);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetLightOn(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_View*)_NativeInstance)->SetLightOn(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_View::SetLightOn()
{
    ((::V3d_View*)_NativeInstance)->SetLightOn();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetLightOff(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_View*)_NativeInstance)->SetLightOff(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_View::SetLightOff()
{
    ((::V3d_View*)_NativeInstance)->SetLightOff();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::IsActiveLight(Macad::Occt::Graphic3d_CLight^ theLight)
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsActiveLight(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
    return _result;
}

bool Macad::Occt::V3d_View::SetImmediateUpdate(bool theImmediateUpdate)
{
    bool _result = ((::V3d_View*)_NativeInstance)->SetImmediateUpdate(theImmediateUpdate);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_Trihedron^ Macad::Occt::V3d_View::Trihedron(bool theToCreate)
{
    Handle(::V3d_Trihedron) _result = ((::V3d_View*)_NativeInstance)->Trihedron(theToCreate);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_Trihedron::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_Trihedron^ Macad::Occt::V3d_View::Trihedron()
{
    Handle(::V3d_Trihedron) _result = ((::V3d_View*)_NativeInstance)->Trihedron(true);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_Trihedron::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor, double theSizeRatio, double theAxisDiametr, int theNbFacettes)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance, theSizeRatio, theAxisDiametr, theNbFacettes);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor, double theSizeRatio, double theAxisDiametr)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance, theSizeRatio, theAxisDiametr, 12);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor, double theSizeRatio)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance, theSizeRatio, 0.050000000000000003, 12);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance, 0.80000000000000004, 0.050000000000000003, 12);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, Quantity_NOC_BLUE1, 0.80000000000000004, 0.050000000000000003, 12);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup(Macad::Occt::Quantity_Color^ theXColor)
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(*(::Quantity_Color*)theXColor->NativeInstance, Quantity_NOC_GREEN, Quantity_NOC_BLUE1, 0.80000000000000004, 0.050000000000000003, 12);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
}

void Macad::Occt::V3d_View::ZBufferTriedronSetup()
{
    ((::V3d_View*)_NativeInstance)->ZBufferTriedronSetup(Quantity_NOC_RED, Quantity_NOC_GREEN, Quantity_NOC_BLUE1, 0.80000000000000004, 0.050000000000000003, 12);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::TriedronDisplay(Macad::Occt::Aspect_TypeOfTriedronPosition thePosition, Macad::Occt::Quantity_Color^ theColor, double theScale, Macad::Occt::V3d_TypeOfVisualization theMode)
{
    ((::V3d_View*)_NativeInstance)->TriedronDisplay((::Aspect_TypeOfTriedronPosition)thePosition, *(::Quantity_Color*)theColor->NativeInstance, theScale, (::V3d_TypeOfVisualization)theMode);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

void Macad::Occt::V3d_View::TriedronDisplay(Macad::Occt::Aspect_TypeOfTriedronPosition thePosition, Macad::Occt::Quantity_Color^ theColor, double theScale)
{
    ((::V3d_View*)_NativeInstance)->TriedronDisplay((::Aspect_TypeOfTriedronPosition)thePosition, *(::Quantity_Color*)theColor->NativeInstance, theScale, V3d_WIREFRAME);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

void Macad::Occt::V3d_View::TriedronDisplay(Macad::Occt::Aspect_TypeOfTriedronPosition thePosition, Macad::Occt::Quantity_Color^ theColor)
{
    ((::V3d_View*)_NativeInstance)->TriedronDisplay((::Aspect_TypeOfTriedronPosition)thePosition, *(::Quantity_Color*)theColor->NativeInstance, 0.02, V3d_WIREFRAME);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

void Macad::Occt::V3d_View::TriedronDisplay(Macad::Occt::Aspect_TypeOfTriedronPosition thePosition)
{
    ((::V3d_View*)_NativeInstance)->TriedronDisplay((::Aspect_TypeOfTriedronPosition)thePosition, Quantity_NOC_WHITE, 0.02, V3d_WIREFRAME);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::TriedronDisplay()
{
    ((::V3d_View*)_NativeInstance)->TriedronDisplay(Aspect_TOTP_CENTER, Quantity_NOC_WHITE, 0.02, V3d_WIREFRAME);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::TriedronErase()
{
    ((::V3d_View*)_NativeInstance)->TriedronErase();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_GraduatedTrihedron^ Macad::Occt::V3d_View::GetGraduatedTrihedron()
{
    ::Graphic3d_GraduatedTrihedron* _result = new ::Graphic3d_GraduatedTrihedron();
    *_result = (::Graphic3d_GraduatedTrihedron)((::V3d_View*)_NativeInstance)->GetGraduatedTrihedron();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Graphic3d_GraduatedTrihedron(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::GraduatedTrihedronDisplay(Macad::Occt::Graphic3d_GraduatedTrihedron^ theTrihedronData)
{
    ((::V3d_View*)_NativeInstance)->GraduatedTrihedronDisplay(*(::Graphic3d_GraduatedTrihedron*)theTrihedronData->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theTrihedronData);
}

void Macad::Occt::V3d_View::GraduatedTrihedronErase()
{
    ((::V3d_View*)_NativeInstance)->GraduatedTrihedronErase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetFront()
{
    ((::V3d_View*)_NativeInstance)->SetFront();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Ax, double Ay, double Az, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Ax, Ay, Az, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Ax, double Ay, double Az)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Ax, Ay, Az, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Ax, double Ay, double Az, double X, double Y, double Z, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Ax, Ay, Az, X, Y, Z, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Ax, double Ay, double Az, double X, double Y, double Z)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Ax, Ay, Az, X, Y, Z, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(Macad::Occt::V3d_TypeOfAxe Axe, double Angle, double X, double Y, double Z, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Rotate((::V3d_TypeOfAxe)Axe, Angle, X, Y, Z, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(Macad::Occt::V3d_TypeOfAxe Axe, double Angle, double X, double Y, double Z)
{
    ((::V3d_View*)_NativeInstance)->Rotate((::V3d_TypeOfAxe)Axe, Angle, X, Y, Z, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(Macad::Occt::V3d_TypeOfAxe Axe, double Angle, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Rotate((::V3d_TypeOfAxe)Axe, Angle, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(Macad::Occt::V3d_TypeOfAxe Axe, double Angle)
{
    ((::V3d_View*)_NativeInstance)->Rotate((::V3d_TypeOfAxe)Axe, Angle, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Angle, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Angle, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotate(double Angle)
{
    ((::V3d_View*)_NativeInstance)->Rotate(Angle, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(double Dx, double Dy, double Dz, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Move(Dx, Dy, Dz, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(double Dx, double Dy, double Dz)
{
    ((::V3d_View*)_NativeInstance)->Move(Dx, Dy, Dz, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(Macad::Occt::V3d_TypeOfAxe Axe, double Length, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Move((::V3d_TypeOfAxe)Axe, Length, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(Macad::Occt::V3d_TypeOfAxe Axe, double Length)
{
    ((::V3d_View*)_NativeInstance)->Move((::V3d_TypeOfAxe)Axe, Length, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(double Length, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Move(Length, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Move(double Length)
{
    ((::V3d_View*)_NativeInstance)->Move(Length, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(double Dx, double Dy, double Dz, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Translate(Dx, Dy, Dz, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(double Dx, double Dy, double Dz)
{
    ((::V3d_View*)_NativeInstance)->Translate(Dx, Dy, Dz, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(Macad::Occt::V3d_TypeOfAxe Axe, double Length, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Translate((::V3d_TypeOfAxe)Axe, Length, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(Macad::Occt::V3d_TypeOfAxe Axe, double Length)
{
    ((::V3d_View*)_NativeInstance)->Translate((::V3d_TypeOfAxe)Axe, Length, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(double Length, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Translate(Length, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Translate(double Length)
{
    ((::V3d_View*)_NativeInstance)->Translate(Length, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Place(int theXp, int theYp, double theZoomFactor)
{
    ((::V3d_View*)_NativeInstance)->Place(theXp, theYp, theZoomFactor);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Place(int theXp, int theYp)
{
    ((::V3d_View*)_NativeInstance)->Place(theXp, theYp, 1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(double Ax, double Ay, double Az, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Turn(Ax, Ay, Az, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(double Ax, double Ay, double Az)
{
    ((::V3d_View*)_NativeInstance)->Turn(Ax, Ay, Az, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(Macad::Occt::V3d_TypeOfAxe Axe, double Angle, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Turn((::V3d_TypeOfAxe)Axe, Angle, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(Macad::Occt::V3d_TypeOfAxe Axe, double Angle)
{
    ((::V3d_View*)_NativeInstance)->Turn((::V3d_TypeOfAxe)Axe, Angle, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(double Angle, bool Start)
{
    ((::V3d_View*)_NativeInstance)->Turn(Angle, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Turn(double Angle)
{
    ((::V3d_View*)_NativeInstance)->Turn(Angle, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetTwist(double Angle)
{
    ((::V3d_View*)_NativeInstance)->SetTwist(Angle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetEye(double X, double Y, double Z)
{
    ((::V3d_View*)_NativeInstance)->SetEye(X, Y, Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetDepth(double Depth)
{
    ((::V3d_View*)_NativeInstance)->SetDepth(Depth);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetProj(double Vx, double Vy, double Vz)
{
    ((::V3d_View*)_NativeInstance)->SetProj(Vx, Vy, Vz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetProj(Macad::Occt::V3d_TypeOfOrientation theOrientation, bool theIsYup)
{
    ((::V3d_View*)_NativeInstance)->SetProj((::V3d_TypeOfOrientation)theOrientation, theIsYup);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetProj(Macad::Occt::V3d_TypeOfOrientation theOrientation)
{
    ((::V3d_View*)_NativeInstance)->SetProj((::V3d_TypeOfOrientation)theOrientation, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetAt(double X, double Y, double Z)
{
    ((::V3d_View*)_NativeInstance)->SetAt(X, Y, Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetUp(double Vx, double Vy, double Vz)
{
    ((::V3d_View*)_NativeInstance)->SetUp(Vx, Vy, Vz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetUp(Macad::Occt::V3d_TypeOfOrientation Orientation)
{
    ((::V3d_View*)_NativeInstance)->SetUp((::V3d_TypeOfOrientation)Orientation);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetViewOrientationDefault()
{
    ((::V3d_View*)_NativeInstance)->SetViewOrientationDefault();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ResetViewOrientation()
{
    ((::V3d_View*)_NativeInstance)->ResetViewOrientation();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Panning(double theDXv, double theDYv, double theZoomFactor, bool theToStart)
{
    ((::V3d_View*)_NativeInstance)->Panning(theDXv, theDYv, theZoomFactor, theToStart);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Panning(double theDXv, double theDYv, double theZoomFactor)
{
    ((::V3d_View*)_NativeInstance)->Panning(theDXv, theDYv, theZoomFactor, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Panning(double theDXv, double theDYv)
{
    ((::V3d_View*)_NativeInstance)->Panning(theDXv, theDYv, 1, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetCenter(int theXp, int theYp)
{
    ((::V3d_View*)_NativeInstance)->SetCenter(theXp, theYp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetSize(double theSize)
{
    ((::V3d_View*)_NativeInstance)->SetSize(theSize);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetZSize(double SetZSize)
{
    ((::V3d_View*)_NativeInstance)->SetZSize(SetZSize);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetZoom(double Coef, bool Start)
{
    ((::V3d_View*)_NativeInstance)->SetZoom(Coef, Start);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetZoom(double Coef)
{
    ((::V3d_View*)_NativeInstance)->SetZoom(Coef, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetScale(double Coef)
{
    ((::V3d_View*)_NativeInstance)->SetScale(Coef);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetAxialScale(double Sx, double Sy, double Sz)
{
    ((::V3d_View*)_NativeInstance)->SetAxialScale(Sx, Sy, Sz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FitAll(double theMargin, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->FitAll(theMargin, theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FitAll(double theMargin)
{
    ((::V3d_View*)_NativeInstance)->FitAll(theMargin, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FitAll()
{
    ((::V3d_View*)_NativeInstance)->FitAll(0.01, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FitAll(Macad::Occt::Bnd_Box^ theBox, double theMargin, bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->FitAll(*(::Bnd_Box*)theBox->NativeInstance, theMargin, theToUpdate);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

void Macad::Occt::V3d_View::FitAll(Macad::Occt::Bnd_Box^ theBox, double theMargin)
{
    ((::V3d_View*)_NativeInstance)->FitAll(*(::Bnd_Box*)theBox->NativeInstance, theMargin, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

void Macad::Occt::V3d_View::FitAll(Macad::Occt::Bnd_Box^ theBox)
{
    ((::V3d_View*)_NativeInstance)->FitAll(*(::Bnd_Box*)theBox->NativeInstance, 0.01, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theBox);
}

void Macad::Occt::V3d_View::DepthFitAll(double Aspect, double Margin)
{
    ((::V3d_View*)_NativeInstance)->DepthFitAll(Aspect, Margin);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::DepthFitAll(double Aspect)
{
    ((::V3d_View*)_NativeInstance)->DepthFitAll(Aspect, 0.01);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::DepthFitAll()
{
    ((::V3d_View*)_NativeInstance)->DepthFitAll(0.01, 0.01);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FitAll(double theMinXv, double theMinYv, double theMaxXv, double theMaxYv)
{
    ((::V3d_View*)_NativeInstance)->FitAll(theMinXv, theMinYv, theMaxXv, theMaxYv);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::WindowFit(int theMinXp, int theMinYp, int theMaxXp, int theMaxYp)
{
    ((::V3d_View*)_NativeInstance)->WindowFit(theMinXp, theMinYp, theMaxXp, theMaxYp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetViewMappingDefault()
{
    ((::V3d_View*)_NativeInstance)->SetViewMappingDefault();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ResetViewMapping()
{
    ((::V3d_View*)_NativeInstance)->ResetViewMapping();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Reset(bool theToUpdate)
{
    ((::V3d_View*)_NativeInstance)->Reset(theToUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Reset()
{
    ((::V3d_View*)_NativeInstance)->Reset(true);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_View::Convert(int Vp)
{
    double _result = ((::V3d_View*)_NativeInstance)->Convert(Vp);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::Convert(int Xp, int Yp, double% Xv, double% Yv)
{
    pin_ptr<double> pp_Xv = &Xv;
    pin_ptr<double> pp_Yv = &Yv;
    ((::V3d_View*)_NativeInstance)->Convert(Xp, Yp, *(double*)pp_Xv, *(double*)pp_Yv);
    System::GC::KeepAlive(this);
}

int Macad::Occt::V3d_View::Convert(double Vv)
{
    int _result = ((::V3d_View*)_NativeInstance)->Convert(Vv);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::Convert(double Xv, double Yv, int% Xp, int% Yp)
{
    pin_ptr<int> pp_Xp = &Xp;
    pin_ptr<int> pp_Yp = &Yp;
    ((::V3d_View*)_NativeInstance)->Convert(Xv, Yv, *(int*)pp_Xp, *(int*)pp_Yp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Convert(int Xp, int Yp, double% X, double% Y, double% Z)
{
    pin_ptr<double> pp_X = &X;
    pin_ptr<double> pp_Y = &Y;
    pin_ptr<double> pp_Z = &Z;
    ((::V3d_View*)_NativeInstance)->Convert(Xp, Yp, *(double*)pp_X, *(double*)pp_Y, *(double*)pp_Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ConvertWithProj(int Xp, int Yp, double% X, double% Y, double% Z, double% Vx, double% Vy, double% Vz)
{
    pin_ptr<double> pp_X = &X;
    pin_ptr<double> pp_Y = &Y;
    pin_ptr<double> pp_Z = &Z;
    pin_ptr<double> pp_Vx = &Vx;
    pin_ptr<double> pp_Vy = &Vy;
    pin_ptr<double> pp_Vz = &Vz;
    ((::V3d_View*)_NativeInstance)->ConvertWithProj(Xp, Yp, *(double*)pp_X, *(double*)pp_Y, *(double*)pp_Z, *(double*)pp_Vx, *(double*)pp_Vy, *(double*)pp_Vz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ConvertToGrid(int Xp, int Yp, double% Xg, double% Yg, double% Zg)
{
    pin_ptr<double> pp_Xg = &Xg;
    pin_ptr<double> pp_Yg = &Yg;
    pin_ptr<double> pp_Zg = &Zg;
    ((::V3d_View*)_NativeInstance)->ConvertToGrid(Xp, Yp, *(double*)pp_Xg, *(double*)pp_Yg, *(double*)pp_Zg);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ConvertToGrid(double X, double Y, double Z, double% Xg, double% Yg, double% Zg)
{
    pin_ptr<double> pp_Xg = &Xg;
    pin_ptr<double> pp_Yg = &Yg;
    pin_ptr<double> pp_Zg = &Zg;
    ((::V3d_View*)_NativeInstance)->ConvertToGrid(X, Y, Z, *(double*)pp_Xg, *(double*)pp_Yg, *(double*)pp_Zg);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Convert(double X, double Y, double Z, int% Xp, int% Yp)
{
    pin_ptr<int> pp_Xp = &Xp;
    pin_ptr<int> pp_Yp = &Yp;
    ((::V3d_View*)_NativeInstance)->Convert(X, Y, Z, *(int*)pp_Xp, *(int*)pp_Yp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Project(double theX, double theY, double theZ, double% theXp, double% theYp)
{
    pin_ptr<double> pp_theXp = &theXp;
    pin_ptr<double> pp_theYp = &theYp;
    ((::V3d_View*)_NativeInstance)->Project(theX, theY, theZ, *(double*)pp_theXp, *(double*)pp_theYp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Project(double theX, double theY, double theZ, double% theXp, double% theYp, double% theZp)
{
    pin_ptr<double> pp_theXp = &theXp;
    pin_ptr<double> pp_theYp = &theYp;
    pin_ptr<double> pp_theZp = &theZp;
    ((::V3d_View*)_NativeInstance)->Project(theX, theY, theZ, *(double*)pp_theXp, *(double*)pp_theYp, *(double*)pp_theZp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::BackgroundColor(Macad::Occt::Quantity_TypeOfColor Type, double% V1, double% V2, double% V3)
{
    pin_ptr<double> pp_V1 = &V1;
    pin_ptr<double> pp_V2 = &V2;
    pin_ptr<double> pp_V3 = &V3;
    ((::V3d_View*)_NativeInstance)->BackgroundColor((::Quantity_TypeOfColor)Type, *(double*)pp_V1, *(double*)pp_V2, *(double*)pp_V3);
    System::GC::KeepAlive(this);
}

Macad::Occt::Quantity_Color^ Macad::Occt::V3d_View::BackgroundColor()
{
    ::Quantity_Color* _result = new ::Quantity_Color();
    *_result = ((::V3d_View*)_NativeInstance)->BackgroundColor();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Quantity_Color(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::GradientBackgroundColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2)
{
    ((::V3d_View*)_NativeInstance)->GradientBackgroundColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

Macad::Occt::Aspect_GradientBackground^ Macad::Occt::V3d_View::GradientBackground()
{
    ::Aspect_GradientBackground* _result = new ::Aspect_GradientBackground();
    *_result = ((::V3d_View*)_NativeInstance)->GradientBackground();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Aspect_GradientBackground(_result);
    System::GC::KeepAlive(this);
    return _return;
}

double Macad::Occt::V3d_View::Scale()
{
    double _result = ((::V3d_View*)_NativeInstance)->Scale();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::AxialScale(double% Sx, double% Sy, double% Sz)
{
    pin_ptr<double> pp_Sx = &Sx;
    pin_ptr<double> pp_Sy = &Sy;
    pin_ptr<double> pp_Sz = &Sz;
    ((::V3d_View*)_NativeInstance)->AxialScale(*(double*)pp_Sx, *(double*)pp_Sy, *(double*)pp_Sz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Size(double% Width, double% Height)
{
    pin_ptr<double> pp_Width = &Width;
    pin_ptr<double> pp_Height = &Height;
    ((::V3d_View*)_NativeInstance)->Size(*(double*)pp_Width, *(double*)pp_Height);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_View::ZSize()
{
    double _result = ((::V3d_View*)_NativeInstance)->ZSize();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::Eye(double% X, double% Y, double% Z)
{
    pin_ptr<double> pp_X = &X;
    pin_ptr<double> pp_Y = &Y;
    pin_ptr<double> pp_Z = &Z;
    ((::V3d_View*)_NativeInstance)->Eye(*(double*)pp_X, *(double*)pp_Y, *(double*)pp_Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::FocalReferencePoint(double% X, double% Y, double% Z)
{
    pin_ptr<double> pp_X = &X;
    pin_ptr<double> pp_Y = &Y;
    pin_ptr<double> pp_Z = &Z;
    ((::V3d_View*)_NativeInstance)->FocalReferencePoint(*(double*)pp_X, *(double*)pp_Y, *(double*)pp_Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ProjReferenceAxe(int Xpix, int Ypix, double% XP, double% YP, double% ZP, double% VX, double% VY, double% VZ)
{
    pin_ptr<double> pp_XP = &XP;
    pin_ptr<double> pp_YP = &YP;
    pin_ptr<double> pp_ZP = &ZP;
    pin_ptr<double> pp_VX = &VX;
    pin_ptr<double> pp_VY = &VY;
    pin_ptr<double> pp_VZ = &VZ;
    ((::V3d_View*)_NativeInstance)->ProjReferenceAxe(Xpix, Ypix, *(double*)pp_XP, *(double*)pp_YP, *(double*)pp_ZP, *(double*)pp_VX, *(double*)pp_VY, *(double*)pp_VZ);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_View::Depth()
{
    double _result = ((::V3d_View*)_NativeInstance)->Depth();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::Proj(double% Vx, double% Vy, double% Vz)
{
    pin_ptr<double> pp_Vx = &Vx;
    pin_ptr<double> pp_Vy = &Vy;
    pin_ptr<double> pp_Vz = &Vz;
    ((::V3d_View*)_NativeInstance)->Proj(*(double*)pp_Vx, *(double*)pp_Vy, *(double*)pp_Vz);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::At(double% X, double% Y, double% Z)
{
    pin_ptr<double> pp_X = &X;
    pin_ptr<double> pp_Y = &Y;
    pin_ptr<double> pp_Z = &Z;
    ((::V3d_View*)_NativeInstance)->At(*(double*)pp_X, *(double*)pp_Y, *(double*)pp_Z);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Up(double% Vx, double% Vy, double% Vz)
{
    pin_ptr<double> pp_Vx = &Vx;
    pin_ptr<double> pp_Vy = &Vy;
    pin_ptr<double> pp_Vz = &Vz;
    ((::V3d_View*)_NativeInstance)->Up(*(double*)pp_Vx, *(double*)pp_Vy, *(double*)pp_Vz);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_View::Twist()
{
    double _result = ((::V3d_View*)_NativeInstance)->Twist();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Graphic3d_TypeOfShadingModel Macad::Occt::V3d_View::ShadingModel()
{
    ::Graphic3d_TypeOfShadingModel _result = ((::V3d_View*)_NativeInstance)->ShadingModel();
    auto _return = (Macad::Occt::Graphic3d_TypeOfShadingModel)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::SetShadingModel(Macad::Occt::Graphic3d_TypeOfShadingModel theShadingModel)
{
    ((::V3d_View*)_NativeInstance)->SetShadingModel((::Graphic3d_TypeOfShadingModel)theShadingModel);
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_TextureEnv^ Macad::Occt::V3d_View::TextureEnv()
{
    Handle(::Graphic3d_TextureEnv) _result = ((::V3d_View*)_NativeInstance)->TextureEnv();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_TextureEnv::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_TypeOfVisualization Macad::Occt::V3d_View::Visualization()
{
    ::V3d_TypeOfVisualization _result = ((::V3d_View*)_NativeInstance)->Visualization();
    auto _return = (Macad::Occt::V3d_TypeOfVisualization)_result;
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_ListOfLight^ Macad::Occt::V3d_View::ActiveLights()
{
    ::V3d_ListOfLight* _result = new ::V3d_ListOfLight();
    *_result = (::V3d_ListOfLight)((::V3d_View*)_NativeInstance)->ActiveLights();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfLight(_result);
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::V3d_View::LightLimit()
{
    int _result = ((::V3d_View*)_NativeInstance)->LightLimit();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_Viewer^ Macad::Occt::V3d_View::Viewer()
{
    Handle(::V3d_Viewer) _result = ((::V3d_View*)_NativeInstance)->Viewer();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_Viewer::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::V3d_View::IfWindow()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IfWindow();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Aspect_Window^ Macad::Occt::V3d_View::Window()
{
    Handle(::Aspect_Window) _result = ((::V3d_View*)_NativeInstance)->Window();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Aspect_Window::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_TypeOfView Macad::Occt::V3d_View::Type()
{
    ::V3d_TypeOfView _result = ((::V3d_View*)_NativeInstance)->Type();
    auto _return = (Macad::Occt::V3d_TypeOfView)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::Pan(int theDXp, int theDYp, double theZoomFactor, bool theToStart)
{
    ((::V3d_View*)_NativeInstance)->Pan(theDXp, theDYp, theZoomFactor, theToStart);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Pan(int theDXp, int theDYp, double theZoomFactor)
{
    ((::V3d_View*)_NativeInstance)->Pan(theDXp, theDYp, theZoomFactor, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Pan(int theDXp, int theDYp)
{
    ((::V3d_View*)_NativeInstance)->Pan(theDXp, theDYp, 1, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Zoom(int theXp1, int theYp1, int theXp2, int theYp2)
{
    ((::V3d_View*)_NativeInstance)->Zoom(theXp1, theYp1, theXp2, theYp2);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::StartZoomAtPoint(int theXp, int theYp)
{
    ((::V3d_View*)_NativeInstance)->StartZoomAtPoint(theXp, theYp);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::ZoomAtPoint(int theMouseStartX, int theMouseStartY, int theMouseEndX, int theMouseEndY)
{
    ((::V3d_View*)_NativeInstance)->ZoomAtPoint(theMouseStartX, theMouseStartY, theMouseEndX, theMouseEndY);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::AxialScale(int Dx, int Dy, Macad::Occt::V3d_TypeOfAxe Axis)
{
    ((::V3d_View*)_NativeInstance)->AxialScale(Dx, Dy, (::V3d_TypeOfAxe)Axis);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::StartRotation(int X, int Y, double zRotationThreshold)
{
    ((::V3d_View*)_NativeInstance)->StartRotation(X, Y, zRotationThreshold);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::StartRotation(int X, int Y)
{
    ((::V3d_View*)_NativeInstance)->StartRotation(X, Y, 0.);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::Rotation(int X, int Y)
{
    ((::V3d_View*)_NativeInstance)->Rotation(X, Y);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetFocale(double Focale)
{
    ((::V3d_View*)_NativeInstance)->SetFocale(Focale);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_View::Focale()
{
    double _result = ((::V3d_View*)_NativeInstance)->Focale();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Graphic3d_CView^ Macad::Occt::V3d_View::View()
{
    Handle(::Graphic3d_CView) _result = ((::V3d_View*)_NativeInstance)->View();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CView::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::SetComputedMode(bool theMode)
{
    ((::V3d_View*)_NativeInstance)->SetComputedMode(theMode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::ComputedMode()
{
    bool _result = ((::V3d_View*)_NativeInstance)->ComputedMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::WindowFitAll(int Xmin, int Ymin, int Xmax, int Ymax)
{
    ((::V3d_View*)_NativeInstance)->WindowFitAll(Xmin, Ymin, Xmax, Ymax);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::FitMinMax(Macad::Occt::Graphic3d_Camera^ theCamera, Macad::Occt::Bnd_Box^ theBox, double theMargin, double theResolution, bool theToEnlargeIfLine)
{
    bool _result = ((::V3d_View*)_NativeInstance)->FitMinMax(Handle(::Graphic3d_Camera)(theCamera->NativeInstance), *(::Bnd_Box*)theBox->NativeInstance, theMargin, theResolution, theToEnlargeIfLine);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCamera);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::V3d_View::FitMinMax(Macad::Occt::Graphic3d_Camera^ theCamera, Macad::Occt::Bnd_Box^ theBox, double theMargin, double theResolution)
{
    bool _result = ((::V3d_View*)_NativeInstance)->FitMinMax(Handle(::Graphic3d_Camera)(theCamera->NativeInstance), *(::Bnd_Box*)theBox->NativeInstance, theMargin, theResolution, true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCamera);
    System::GC::KeepAlive(theBox);
    return _result;
}

bool Macad::Occt::V3d_View::FitMinMax(Macad::Occt::Graphic3d_Camera^ theCamera, Macad::Occt::Bnd_Box^ theBox, double theMargin)
{
    bool _result = ((::V3d_View*)_NativeInstance)->FitMinMax(Handle(::Graphic3d_Camera)(theCamera->NativeInstance), *(::Bnd_Box*)theBox->NativeInstance, theMargin, 0., true);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCamera);
    System::GC::KeepAlive(theBox);
    return _result;
}

void Macad::Occt::V3d_View::SetGrid(Macad::Occt::Ax3 aPlane, Macad::Occt::Aspect_Grid^ aGrid)
{
    pin_ptr<Macad::Occt::Ax3> pp_aPlane = &aPlane;
    ((::V3d_View*)_NativeInstance)->SetGrid(*(gp_Ax3*)pp_aPlane, Handle(::Aspect_Grid)(aGrid->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aGrid);
}

void Macad::Occt::V3d_View::SetGridActivity(bool aFlag)
{
    ((::V3d_View*)_NativeInstance)->SetGridActivity(aFlag);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::Dump(System::String^ theFile, Macad::Occt::Graphic3d_BufferType theBufferType)
{
    const char* sz_theFile = (char*)(void*)Marshal::StringToHGlobalAnsi(theFile);
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->Dump(sz_theFile, *(::Graphic3d_BufferType*)pp_theBufferType);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theFile);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::V3d_View::Dump(System::String^ theFile)
{
    const char* sz_theFile = (char*)(void*)Marshal::StringToHGlobalAnsi(theFile);
    bool _result = ((::V3d_View*)_NativeInstance)->Dump(sz_theFile, Graphic3d_BT_RGB);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theFile);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, Macad::Occt::V3d_ImageDumpOptions^ theParams)
{
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, *(::V3d_ImageDumpOptions*)theParams->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    System::GC::KeepAlive(theParams);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType, bool theToAdjustAspect, int theTargetZLayerId, int theIsSingleLayer, Macad::Occt::V3d_StereoDumpOptions theStereoOptions, System::String^ theLightName)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    const char* sz_theLightName = (char*)(void*)Marshal::StringToHGlobalAnsi(theLightName);
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, theToAdjustAspect, theTargetZLayerId, theIsSingleLayer, (::V3d_StereoDumpOptions)theStereoOptions, sz_theLightName);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theLightName);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType, bool theToAdjustAspect, int theTargetZLayerId, int theIsSingleLayer, Macad::Occt::V3d_StereoDumpOptions theStereoOptions)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, theToAdjustAspect, theTargetZLayerId, theIsSingleLayer, (::V3d_StereoDumpOptions)theStereoOptions, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType, bool theToAdjustAspect, int theTargetZLayerId, int theIsSingleLayer)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, theToAdjustAspect, theTargetZLayerId, theIsSingleLayer, V3d_SDO_MONO, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType, bool theToAdjustAspect, int theTargetZLayerId)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, theToAdjustAspect, theTargetZLayerId, false, V3d_SDO_MONO, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType, bool theToAdjustAspect)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, theToAdjustAspect, Graphic3d_ZLayerId_BotOSD, false, V3d_SDO_MONO, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight, Macad::Occt::Graphic3d_BufferType theBufferType)
{
    pin_ptr<Macad::Occt::Graphic3d_BufferType> pp_theBufferType = &theBufferType;
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, *(::Graphic3d_BufferType*)pp_theBufferType, true, Graphic3d_ZLayerId_BotOSD, false, V3d_SDO_MONO, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

bool Macad::Occt::V3d_View::ToPixMap(Macad::Occt::Image_PixMap^ theImage, int theWidth, int theHeight)
{
    bool _result = ((::V3d_View*)_NativeInstance)->ToPixMap(*(::Image_PixMap*)theImage->NativeInstance, theWidth, theHeight, Graphic3d_BT_RGB, true, Graphic3d_ZLayerId_BotOSD, false, V3d_SDO_MONO, "");
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theImage);
    return _result;
}

void Macad::Occt::V3d_View::SetBackFacingModel(Macad::Occt::Graphic3d_TypeOfBackfacingModel theModel)
{
    ((::V3d_View*)_NativeInstance)->SetBackFacingModel((::Graphic3d_TypeOfBackfacingModel)theModel);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::SetBackFacingModel()
{
    ((::V3d_View*)_NativeInstance)->SetBackFacingModel(Graphic3d_TypeOfBackfacingModel_Auto);
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_TypeOfBackfacingModel Macad::Occt::V3d_View::BackFacingModel()
{
    ::Graphic3d_TypeOfBackfacingModel _result = ((::V3d_View*)_NativeInstance)->BackFacingModel();
    auto _return = (Macad::Occt::Graphic3d_TypeOfBackfacingModel)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::AddClipPlane(Macad::Occt::Graphic3d_ClipPlane^ thePlane)
{
    ((::V3d_View*)_NativeInstance)->AddClipPlane(Handle(::Graphic3d_ClipPlane)(thePlane->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePlane);
}

void Macad::Occt::V3d_View::RemoveClipPlane(Macad::Occt::Graphic3d_ClipPlane^ thePlane)
{
    ((::V3d_View*)_NativeInstance)->RemoveClipPlane(Handle(::Graphic3d_ClipPlane)(thePlane->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePlane);
}

Macad::Occt::Graphic3d_SequenceOfHClipPlane^ Macad::Occt::V3d_View::ClipPlanes()
{
    Handle(::Graphic3d_SequenceOfHClipPlane) _result = ((::V3d_View*)_NativeInstance)->ClipPlanes();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_SequenceOfHClipPlane::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::SetClipPlanes(Macad::Occt::Graphic3d_SequenceOfHClipPlane^ thePlanes)
{
    ((::V3d_View*)_NativeInstance)->SetClipPlanes(Handle(::Graphic3d_SequenceOfHClipPlane)(thePlanes->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePlanes);
}

int Macad::Occt::V3d_View::PlaneLimit()
{
    int _result = ((::V3d_View*)_NativeInstance)->PlaneLimit();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::SetCamera(Macad::Occt::Graphic3d_Camera^ theCamera)
{
    ((::V3d_View*)_NativeInstance)->SetCamera(Handle(::Graphic3d_Camera)(theCamera->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theCamera);
}

Macad::Occt::Graphic3d_Camera^ Macad::Occt::V3d_View::Camera()
{
    Handle(::Graphic3d_Camera) _result = ((::V3d_View*)_NativeInstance)->Camera();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_Camera::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_Camera^ Macad::Occt::V3d_View::DefaultCamera()
{
    Handle(::Graphic3d_Camera) _result = ((::V3d_View*)_NativeInstance)->DefaultCamera();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_Camera::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_RenderingParams^ Macad::Occt::V3d_View::RenderingParams()
{
    ::Graphic3d_RenderingParams* _result = new ::Graphic3d_RenderingParams();
    *_result = (::Graphic3d_RenderingParams)((::V3d_View*)_NativeInstance)->RenderingParams();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Graphic3d_RenderingParams(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::V3d_View::IsCullingEnabled()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsCullingEnabled();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::SetFrustumCulling(bool theMode)
{
    ((::V3d_View*)_NativeInstance)->SetFrustumCulling(theMode);
    System::GC::KeepAlive(this);
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::V3d_View::StatisticInformation()
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::V3d_View*)_NativeInstance)->StatisticInformation();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Pnt Macad::Occt::V3d_View::GravityPoint()
{
    ::gp_Pnt _nativeResult = ((::V3d_View*)_NativeInstance)->GravityPoint();
    auto _return = Macad::Occt::Pnt(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_View::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::V3d_View*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_View::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::V3d_View*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::IsSubview()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IsSubview();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_View::ParentView()
{
    ::V3d_View* _result = ((::V3d_View*)_NativeInstance)->ParentView();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_View(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_View::PickSubview(Macad::Occt::Graphic3d_Vec2i^ thePnt)
{
    Handle(::V3d_View) _result = ((::V3d_View*)_NativeInstance)->PickSubview(*(::Graphic3d_Vec2i*)thePnt->NativeInstance);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePnt);
    return _return;
}

void Macad::Occt::V3d_View::AddSubview(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_View*)_NativeInstance)->AddSubview(Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

bool Macad::Occt::V3d_View::RemoveSubview(Macad::Occt::V3d_View^ theView)
{
    bool _result = ((::V3d_View*)_NativeInstance)->RemoveSubview((::V3d_View*)theView->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
    return _result;
}

bool Macad::Occt::V3d_View::IfMoreLights()
{
    bool _result = ((::V3d_View*)_NativeInstance)->IfMoreLights();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::InitActiveLights()
{
    ((::V3d_View*)_NativeInstance)->InitActiveLights();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_View::MoreActiveLights()
{
    bool _result = ((::V3d_View*)_NativeInstance)->MoreActiveLights();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_View::NextActiveLights()
{
    ((::V3d_View*)_NativeInstance)->NextActiveLights();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_View::ActiveLight()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_View*)_NativeInstance)->ActiveLight();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_View::CreateDowncasted(::V3d_View* instance)
{
    return gcnew Macad::Occt::V3d_View( instance );
}



//---------------------------------------------------------------------
//  Class  V3d
//---------------------------------------------------------------------

Macad::Occt::V3d::V3d()
    : Macad::Occt::BaseClass<::V3d>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::V3d();
}

Macad::Occt::Dir Macad::Occt::V3d::GetProjAxis(Macad::Occt::V3d_TypeOfOrientation theOrientation)
{
    ::gp_Dir _nativeResult = ::V3d::GetProjAxis((::V3d_TypeOfOrientation)theOrientation);
    return Macad::Occt::Dir(_nativeResult);
}

void Macad::Occt::V3d::ArrowOfRadius(Macad::Occt::Graphic3d_Group^ garrow, double X0, double Y0, double Z0, double DX, double DY, double DZ, double Alpha, double Lng)
{
    ::V3d::ArrowOfRadius(Handle(::Graphic3d_Group)(garrow->NativeInstance), X0, Y0, Z0, DX, DY, DZ, Alpha, Lng);
    System::GC::KeepAlive(garrow);
}

void Macad::Occt::V3d::CircleInPlane(Macad::Occt::Graphic3d_Group^ gcircle, double X0, double Y0, double Z0, double VX, double VY, double VZ, double Radius)
{
    ::V3d::CircleInPlane(Handle(::Graphic3d_Group)(gcircle->NativeInstance), X0, Y0, Z0, VX, VY, VZ, Radius);
    System::GC::KeepAlive(gcircle);
}

void Macad::Occt::V3d::SwitchViewsinWindow(Macad::Occt::V3d_View^ aPreviousView, Macad::Occt::V3d_View^ aNextView)
{
    ::V3d::SwitchViewsinWindow(Handle(::V3d_View)(aPreviousView->NativeInstance), Handle(::V3d_View)(aNextView->NativeInstance));
    System::GC::KeepAlive(aPreviousView);
    System::GC::KeepAlive(aNextView);
}

System::String^ Macad::Occt::V3d::TypeOfOrientationToString(Macad::Occt::V3d_TypeOfOrientation theType)
{
    Standard_CString _result = ::V3d::TypeOfOrientationToString((::V3d_TypeOfOrientation)theType);
    return gcnew System::String(_result);
}

Macad::Occt::V3d_TypeOfOrientation Macad::Occt::V3d::TypeOfOrientationFromString(System::String^ theTypeString)
{
    const char* sz_theTypeString = (char*)(void*)Marshal::StringToHGlobalAnsi(theTypeString);
    ::V3d_TypeOfOrientation _result = ::V3d::TypeOfOrientationFromString(sz_theTypeString);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theTypeString);
    return (Macad::Occt::V3d_TypeOfOrientation)_result;
}

bool Macad::Occt::V3d::TypeOfOrientationFromString(System::String^ theTypeString, Macad::Occt::V3d_TypeOfOrientation% theType)
{
    const char* sz_theTypeString = (char*)(void*)Marshal::StringToHGlobalAnsi(theTypeString);
    pin_ptr<Macad::Occt::V3d_TypeOfOrientation> pp_theType = &theType;
    bool _result = ::V3d::TypeOfOrientationFromString(sz_theTypeString, *(::V3d_TypeOfOrientation*)pp_theType);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theTypeString);
    return _result;
}



//---------------------------------------------------------------------
//  Class  V3d_AmbientLight
//---------------------------------------------------------------------

Macad::Occt::V3d_AmbientLight::V3d_AmbientLight(Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::Graphic3d_CLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_AmbientLight(*(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_AmbientLight::V3d_AmbientLight()
    : Macad::Occt::Graphic3d_CLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_AmbientLight(Quantity_NOC_WHITE);
}

Macad::Occt::V3d_AmbientLight^ Macad::Occt::V3d_AmbientLight::CreateDowncasted(::V3d_AmbientLight* instance)
{
    return gcnew Macad::Occt::V3d_AmbientLight( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_BadValue
//---------------------------------------------------------------------

Macad::Occt::V3d_BadValue::V3d_BadValue()
    : Macad::Occt::Standard_OutOfRange(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_BadValue();
}

Macad::Occt::V3d_BadValue::V3d_BadValue(System::String^ theMessage)
    : Macad::Occt::Standard_OutOfRange(BaseClass::InitMode::Uninitialized)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    NativeInstance = new ::V3d_BadValue(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
}

Macad::Occt::V3d_BadValue::V3d_BadValue(System::String^ theMessage, System::String^ theStackTrace)
    : Macad::Occt::Standard_OutOfRange(BaseClass::InitMode::Uninitialized)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    const char* sz_theStackTrace = (char*)(void*)Marshal::StringToHGlobalAnsi(theStackTrace);
    NativeInstance = new ::V3d_BadValue(sz_theMessage, sz_theStackTrace);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theStackTrace);
}

void Macad::Occt::V3d_BadValue::Raise(System::String^ theMessage)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    ::V3d_BadValue::Raise(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
}

void Macad::Occt::V3d_BadValue::Raise()
{
    ::V3d_BadValue::Raise("");
}

Macad::Occt::V3d_BadValue^ Macad::Occt::V3d_BadValue::NewInstance(System::String^ theMessage)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    Handle(::V3d_BadValue) _result = ::V3d_BadValue::NewInstance(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_BadValue::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_BadValue^ Macad::Occt::V3d_BadValue::NewInstance()
{
    Handle(::V3d_BadValue) _result = ::V3d_BadValue::NewInstance("");
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_BadValue::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_BadValue^ Macad::Occt::V3d_BadValue::NewInstance(System::String^ theMessage, System::String^ theStackTrace)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    const char* sz_theStackTrace = (char*)(void*)Marshal::StringToHGlobalAnsi(theStackTrace);
    Handle(::V3d_BadValue) _result = ::V3d_BadValue::NewInstance(sz_theMessage, sz_theStackTrace);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theStackTrace);
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_BadValue::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_BadValue^ Macad::Occt::V3d_BadValue::CreateDowncasted(::V3d_BadValue* instance)
{
    return gcnew Macad::Occt::V3d_BadValue( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_Viewer
//---------------------------------------------------------------------

Macad::Occt::V3d_Viewer::V3d_Viewer(Macad::Occt::Graphic3d_GraphicDriver^ theDriver)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Viewer(Handle(::Graphic3d_GraphicDriver)(theDriver->NativeInstance));
    System::GC::KeepAlive(theDriver);
}

bool Macad::Occt::V3d_Viewer::IfMoreViews()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->IfMoreViews();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_Viewer::CreateView()
{
    Handle(::V3d_View) _result = ((::V3d_Viewer*)_NativeInstance)->CreateView();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetViewOn()
{
    ((::V3d_Viewer*)_NativeInstance)->SetViewOn();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetViewOn(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_Viewer*)_NativeInstance)->SetViewOn(Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

void Macad::Occt::V3d_Viewer::SetViewOff()
{
    ((::V3d_Viewer*)_NativeInstance)->SetViewOff();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetViewOff(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_Viewer*)_NativeInstance)->SetViewOff(Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

void Macad::Occt::V3d_Viewer::Update()
{
    ((::V3d_Viewer*)_NativeInstance)->Update();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::Redraw()
{
    ((::V3d_Viewer*)_NativeInstance)->Redraw();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::RedrawImmediate()
{
    ((::V3d_Viewer*)_NativeInstance)->RedrawImmediate();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::Invalidate()
{
    ((::V3d_Viewer*)_NativeInstance)->Invalidate();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::Remove()
{
    ((::V3d_Viewer*)_NativeInstance)->Remove();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_GraphicDriver^ Macad::Occt::V3d_Viewer::Driver()
{
    Handle(::Graphic3d_GraphicDriver) _result = ((::V3d_Viewer*)_NativeInstance)->Driver();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_GraphicDriver::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_StructureManager^ Macad::Occt::V3d_Viewer::StructureManager()
{
    Handle(::Graphic3d_StructureManager) _result = ((::V3d_Viewer*)_NativeInstance)->StructureManager();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_StructureManager::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Graphic3d_RenderingParams^ Macad::Occt::V3d_Viewer::DefaultRenderingParams()
{
    ::Graphic3d_RenderingParams* _result = new ::Graphic3d_RenderingParams();
    *_result = (::Graphic3d_RenderingParams)((::V3d_Viewer*)_NativeInstance)->DefaultRenderingParams();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Graphic3d_RenderingParams(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultRenderingParams(Macad::Occt::Graphic3d_RenderingParams^ theParams)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultRenderingParams(*(::Graphic3d_RenderingParams*)theParams->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theParams);
}

void Macad::Occt::V3d_Viewer::SetDefaultBackgroundColor(Macad::Occt::Quantity_Color^ theColor)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultBackgroundColor(*(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::Aspect_GradientBackground^ Macad::Occt::V3d_Viewer::GetGradientBackground()
{
    ::Aspect_GradientBackground* _result = new ::Aspect_GradientBackground();
    *_result = (::Aspect_GradientBackground)((::V3d_Viewer*)_NativeInstance)->GetGradientBackground();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Aspect_GradientBackground(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2, Macad::Occt::Aspect_GradientFillMethod theFillStyle)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance, (::Aspect_GradientFillMethod)theFillStyle);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

void Macad::Occt::V3d_Viewer::SetDefaultBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance, Aspect_GradientFillMethod_Horizontal);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

double Macad::Occt::V3d_Viewer::DefaultViewSize()
{
    double _result = ((::V3d_Viewer*)_NativeInstance)->DefaultViewSize();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::SetDefaultViewSize(double theSize)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultViewSize(theSize);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_TypeOfOrientation Macad::Occt::V3d_Viewer::DefaultViewProj()
{
    ::V3d_TypeOfOrientation _result = ((::V3d_Viewer*)_NativeInstance)->DefaultViewProj();
    auto _return = (Macad::Occt::V3d_TypeOfOrientation)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultViewProj(Macad::Occt::V3d_TypeOfOrientation theOrientation)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultViewProj((::V3d_TypeOfOrientation)theOrientation);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_TypeOfVisualization Macad::Occt::V3d_Viewer::DefaultVisualization()
{
    ::V3d_TypeOfVisualization _result = ((::V3d_Viewer*)_NativeInstance)->DefaultVisualization();
    auto _return = (Macad::Occt::V3d_TypeOfVisualization)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultVisualization(Macad::Occt::V3d_TypeOfVisualization theType)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultVisualization((::V3d_TypeOfVisualization)theType);
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_TypeOfShadingModel Macad::Occt::V3d_Viewer::DefaultShadingModel()
{
    ::Graphic3d_TypeOfShadingModel _result = ((::V3d_Viewer*)_NativeInstance)->DefaultShadingModel();
    auto _return = (Macad::Occt::Graphic3d_TypeOfShadingModel)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultShadingModel(Macad::Occt::Graphic3d_TypeOfShadingModel theType)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultShadingModel((::Graphic3d_TypeOfShadingModel)theType);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_TypeOfView Macad::Occt::V3d_Viewer::DefaultTypeOfView()
{
    ::V3d_TypeOfView _result = ((::V3d_Viewer*)_NativeInstance)->DefaultTypeOfView();
    auto _return = (Macad::Occt::V3d_TypeOfView)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultTypeOfView(Macad::Occt::V3d_TypeOfView theType)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultTypeOfView((::V3d_TypeOfView)theType);
    System::GC::KeepAlive(this);
}

Macad::Occt::Quantity_Color^ Macad::Occt::V3d_Viewer::DefaultBackgroundColor()
{
    ::Quantity_Color* _result = new ::Quantity_Color();
    *_result = ((::V3d_Viewer*)_NativeInstance)->DefaultBackgroundColor();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Quantity_Color(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::DefaultBgGradientColors(Macad::Occt::Quantity_Color^ theColor1, Macad::Occt::Quantity_Color^ theColor2)
{
    ((::V3d_Viewer*)_NativeInstance)->DefaultBgGradientColors(*(::Quantity_Color*)theColor1->NativeInstance, *(::Quantity_Color*)theColor2->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor1);
    System::GC::KeepAlive(theColor2);
}

void Macad::Occt::V3d_Viewer::GetAllZLayers(Macad::Occt::TColStd_SequenceOfInteger^ theLayerSeq)
{
    ((::V3d_Viewer*)_NativeInstance)->GetAllZLayers(*(::TColStd_SequenceOfInteger*)theLayerSeq->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLayerSeq);
}

bool Macad::Occt::V3d_Viewer::AddZLayer(int% theLayerId, Macad::Occt::Graphic3d_ZLayerSettings^ theSettings)
{
    pin_ptr<int> pp_theLayerId = &theLayerId;
    bool _result = ((::V3d_Viewer*)_NativeInstance)->AddZLayer(*(int*)pp_theLayerId, *(::Graphic3d_ZLayerSettings*)theSettings->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSettings);
    return _result;
}

bool Macad::Occt::V3d_Viewer::AddZLayer(int% theLayerId)
{
    pin_ptr<int> pp_theLayerId = &theLayerId;
    bool _result = ((::V3d_Viewer*)_NativeInstance)->AddZLayer(*(int*)pp_theLayerId, ::Graphic3d_ZLayerSettings());
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::V3d_Viewer::InsertLayerBefore(int% theNewLayerId, Macad::Occt::Graphic3d_ZLayerSettings^ theSettings, int theLayerAfter)
{
    pin_ptr<int> pp_theNewLayerId = &theNewLayerId;
    bool _result = ((::V3d_Viewer*)_NativeInstance)->InsertLayerBefore(*(int*)pp_theNewLayerId, *(::Graphic3d_ZLayerSettings*)theSettings->NativeInstance, theLayerAfter);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSettings);
    return _result;
}

bool Macad::Occt::V3d_Viewer::InsertLayerAfter(int% theNewLayerId, Macad::Occt::Graphic3d_ZLayerSettings^ theSettings, int theLayerBefore)
{
    pin_ptr<int> pp_theNewLayerId = &theNewLayerId;
    bool _result = ((::V3d_Viewer*)_NativeInstance)->InsertLayerAfter(*(int*)pp_theNewLayerId, *(::Graphic3d_ZLayerSettings*)theSettings->NativeInstance, theLayerBefore);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSettings);
    return _result;
}

bool Macad::Occt::V3d_Viewer::RemoveZLayer(int theLayerId)
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->RemoveZLayer(theLayerId);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Graphic3d_ZLayerSettings^ Macad::Occt::V3d_Viewer::ZLayerSettings(int theLayerId)
{
    ::Graphic3d_ZLayerSettings* _result = new ::Graphic3d_ZLayerSettings();
    *_result = (::Graphic3d_ZLayerSettings)((::V3d_Viewer*)_NativeInstance)->ZLayerSettings(theLayerId);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Graphic3d_ZLayerSettings(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetZLayerSettings(int theLayerId, Macad::Occt::Graphic3d_ZLayerSettings^ theSettings)
{
    ((::V3d_Viewer*)_NativeInstance)->SetZLayerSettings(theLayerId, *(::Graphic3d_ZLayerSettings*)theSettings->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSettings);
}

Macad::Occt::V3d_ListOfView^ Macad::Occt::V3d_Viewer::ActiveViews()
{
    ::V3d_ListOfView* _result = new ::V3d_ListOfView();
    *_result = (::V3d_ListOfView)((::V3d_Viewer*)_NativeInstance)->ActiveViews();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfView(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::V3d_Viewer::LastActiveView()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->LastActiveView();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::V3d_ListOfView^ Macad::Occt::V3d_Viewer::DefinedViews()
{
    ::V3d_ListOfView* _result = new ::V3d_ListOfView();
    *_result = (::V3d_ListOfView)((::V3d_Viewer*)_NativeInstance)->DefinedViews();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfView(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetDefaultLights()
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultLights();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetLightOn(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_Viewer*)_NativeInstance)->SetLightOn(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_Viewer::SetLightOn()
{
    ((::V3d_Viewer*)_NativeInstance)->SetLightOn();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetLightOff(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_Viewer*)_NativeInstance)->SetLightOff(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_Viewer::SetLightOff()
{
    ((::V3d_Viewer*)_NativeInstance)->SetLightOff();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::AddLight(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_Viewer*)_NativeInstance)->AddLight(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_Viewer::DelLight(Macad::Occt::Graphic3d_CLight^ theLight)
{
    ((::V3d_Viewer*)_NativeInstance)->DelLight(Handle(::Graphic3d_CLight)(theLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLight);
}

void Macad::Occt::V3d_Viewer::UpdateLights()
{
    ((::V3d_Viewer*)_NativeInstance)->UpdateLights();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::IsGlobalLight(Macad::Occt::Graphic3d_CLight^ TheLight)
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->IsGlobalLight(Handle(::Graphic3d_CLight)(TheLight->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(TheLight);
    return _result;
}

Macad::Occt::V3d_ListOfLight^ Macad::Occt::V3d_Viewer::ActiveLights()
{
    ::V3d_ListOfLight* _result = new ::V3d_ListOfLight();
    *_result = (::V3d_ListOfLight)((::V3d_Viewer*)_NativeInstance)->ActiveLights();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfLight(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_ListOfLight^ Macad::Occt::V3d_Viewer::DefinedLights()
{
    ::V3d_ListOfLight* _result = new ::V3d_ListOfLight();
    *_result = (::V3d_ListOfLight)((::V3d_Viewer*)_NativeInstance)->DefinedLights();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::V3d_ListOfLight(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::Erase()
{
    ((::V3d_Viewer*)_NativeInstance)->Erase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::UnHighlight()
{
    ((::V3d_Viewer*)_NativeInstance)->UnHighlight();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::ComputedMode()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->ComputedMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::SetComputedMode(bool theMode)
{
    ((::V3d_Viewer*)_NativeInstance)->SetComputedMode(theMode);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::DefaultComputedMode()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->DefaultComputedMode();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::SetDefaultComputedMode(bool theMode)
{
    ((::V3d_Viewer*)_NativeInstance)->SetDefaultComputedMode(theMode);
    System::GC::KeepAlive(this);
}

Macad::Occt::Ax3 Macad::Occt::V3d_Viewer::PrivilegedPlane()
{
    ::gp_Ax3 _nativeResult = ((::V3d_Viewer*)_NativeInstance)->PrivilegedPlane();
    auto _return = Macad::Occt::Ax3(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::SetPrivilegedPlane(Macad::Occt::Ax3 thePlane)
{
    pin_ptr<Macad::Occt::Ax3> pp_thePlane = &thePlane;
    ((::V3d_Viewer*)_NativeInstance)->SetPrivilegedPlane(*(gp_Ax3*)pp_thePlane);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::DisplayPrivilegedPlane(bool theOnOff, double theSize)
{
    ((::V3d_Viewer*)_NativeInstance)->DisplayPrivilegedPlane(theOnOff, theSize);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::DisplayPrivilegedPlane(bool theOnOff)
{
    ((::V3d_Viewer*)_NativeInstance)->DisplayPrivilegedPlane(theOnOff, 1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::ActivateGrid(Macad::Occt::Aspect_GridType aGridType, Macad::Occt::Aspect_GridDrawMode aGridDrawMode)
{
    ((::V3d_Viewer*)_NativeInstance)->ActivateGrid((::Aspect_GridType)aGridType, (::Aspect_GridDrawMode)aGridDrawMode);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::DeactivateGrid()
{
    ((::V3d_Viewer*)_NativeInstance)->DeactivateGrid();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetGridEcho(bool showGrid)
{
    ((::V3d_Viewer*)_NativeInstance)->SetGridEcho(showGrid);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetGridEcho()
{
    ((::V3d_Viewer*)_NativeInstance)->SetGridEcho(true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetGridEcho(Macad::Occt::Graphic3d_AspectMarker3d^ aMarker)
{
    ((::V3d_Viewer*)_NativeInstance)->SetGridEcho(Handle(::Graphic3d_AspectMarker3d)(aMarker->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aMarker);
}

bool Macad::Occt::V3d_Viewer::GridEcho()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->GridEcho();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::V3d_Viewer::IsGridActive()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->IsGridActive();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Aspect_Grid^ Macad::Occt::V3d_Viewer::Grid(bool theToCreate)
{
    Handle(::Aspect_Grid) _result = ((::V3d_Viewer*)_NativeInstance)->Grid(theToCreate);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Aspect_Grid::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Aspect_Grid^ Macad::Occt::V3d_Viewer::Grid()
{
    Handle(::Aspect_Grid) _result = ((::V3d_Viewer*)_NativeInstance)->Grid(true);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Aspect_Grid::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Aspect_Grid^ Macad::Occt::V3d_Viewer::Grid(Macad::Occt::Aspect_GridType theGridType, bool theToCreate)
{
    Handle(::Aspect_Grid) _result = ((::V3d_Viewer*)_NativeInstance)->Grid((::Aspect_GridType)theGridType, theToCreate);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Aspect_Grid::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Aspect_Grid^ Macad::Occt::V3d_Viewer::Grid(Macad::Occt::Aspect_GridType theGridType)
{
    Handle(::Aspect_Grid) _result = ((::V3d_Viewer*)_NativeInstance)->Grid((::Aspect_GridType)theGridType, true);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Aspect_Grid::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Aspect_GridType Macad::Occt::V3d_Viewer::GridType()
{
    ::Aspect_GridType _result = ((::V3d_Viewer*)_NativeInstance)->GridType();
    auto _return = (Macad::Occt::Aspect_GridType)_result;
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Aspect_GridDrawMode Macad::Occt::V3d_Viewer::GridDrawMode()
{
    ::Aspect_GridDrawMode _result = ((::V3d_Viewer*)_NativeInstance)->GridDrawMode();
    auto _return = (Macad::Occt::Aspect_GridDrawMode)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::RectangularGridValues(double% theXOrigin, double% theYOrigin, double% theXStep, double% theYStep, double% theRotationAngle)
{
    pin_ptr<double> pp_theXOrigin = &theXOrigin;
    pin_ptr<double> pp_theYOrigin = &theYOrigin;
    pin_ptr<double> pp_theXStep = &theXStep;
    pin_ptr<double> pp_theYStep = &theYStep;
    pin_ptr<double> pp_theRotationAngle = &theRotationAngle;
    ((::V3d_Viewer*)_NativeInstance)->RectangularGridValues(*(double*)pp_theXOrigin, *(double*)pp_theYOrigin, *(double*)pp_theXStep, *(double*)pp_theYStep, *(double*)pp_theRotationAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetRectangularGridValues(double XOrigin, double YOrigin, double XStep, double YStep, double RotationAngle)
{
    ((::V3d_Viewer*)_NativeInstance)->SetRectangularGridValues(XOrigin, YOrigin, XStep, YStep, RotationAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::CircularGridValues(double% theXOrigin, double% theYOrigin, double% theRadiusStep, int% theDivisionNumber, double% theRotationAngle)
{
    pin_ptr<double> pp_theXOrigin = &theXOrigin;
    pin_ptr<double> pp_theYOrigin = &theYOrigin;
    pin_ptr<double> pp_theRadiusStep = &theRadiusStep;
    pin_ptr<int> pp_theDivisionNumber = &theDivisionNumber;
    pin_ptr<double> pp_theRotationAngle = &theRotationAngle;
    ((::V3d_Viewer*)_NativeInstance)->CircularGridValues(*(double*)pp_theXOrigin, *(double*)pp_theYOrigin, *(double*)pp_theRadiusStep, *(int*)pp_theDivisionNumber, *(double*)pp_theRotationAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetCircularGridValues(double XOrigin, double YOrigin, double RadiusStep, int DivisionNumber, double RotationAngle)
{
    ((::V3d_Viewer*)_NativeInstance)->SetCircularGridValues(XOrigin, YOrigin, RadiusStep, DivisionNumber, RotationAngle);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::CircularGridGraphicValues(double% theRadius, double% theOffSet)
{
    pin_ptr<double> pp_theRadius = &theRadius;
    pin_ptr<double> pp_theOffSet = &theOffSet;
    ((::V3d_Viewer*)_NativeInstance)->CircularGridGraphicValues(*(double*)pp_theRadius, *(double*)pp_theOffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetCircularGridGraphicValues(double Radius, double OffSet)
{
    ((::V3d_Viewer*)_NativeInstance)->SetCircularGridGraphicValues(Radius, OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::RectangularGridGraphicValues(double% theXSize, double% theYSize, double% theOffSet)
{
    pin_ptr<double> pp_theXSize = &theXSize;
    pin_ptr<double> pp_theYSize = &theYSize;
    pin_ptr<double> pp_theOffSet = &theOffSet;
    ((::V3d_Viewer*)_NativeInstance)->RectangularGridGraphicValues(*(double*)pp_theXSize, *(double*)pp_theYSize, *(double*)pp_theOffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::SetRectangularGridGraphicValues(double XSize, double YSize, double OffSet)
{
    ((::V3d_Viewer*)_NativeInstance)->SetRectangularGridGraphicValues(XSize, YSize, OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::ShowGridEcho(Macad::Occt::V3d_View^ theView, Macad::Occt::Graphic3d_Vertex^ thePoint)
{
    ((::V3d_Viewer*)_NativeInstance)->ShowGridEcho(Handle(::V3d_View)(theView->NativeInstance), *(::Graphic3d_Vertex*)thePoint->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
    System::GC::KeepAlive(thePoint);
}

void Macad::Occt::V3d_Viewer::HideGridEcho(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_Viewer*)_NativeInstance)->HideGridEcho(Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

bool Macad::Occt::V3d_Viewer::IsActive()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->IsActive();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::InitActiveViews()
{
    ((::V3d_Viewer*)_NativeInstance)->InitActiveViews();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::MoreActiveViews()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->MoreActiveViews();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::NextActiveViews()
{
    ((::V3d_Viewer*)_NativeInstance)->NextActiveViews();
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_Viewer::ActiveView()
{
    Handle(::V3d_View) _result = ((::V3d_Viewer*)_NativeInstance)->ActiveView();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::InitDefinedViews()
{
    ((::V3d_Viewer*)_NativeInstance)->InitDefinedViews();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::MoreDefinedViews()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->MoreDefinedViews();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::NextDefinedViews()
{
    ((::V3d_Viewer*)_NativeInstance)->NextDefinedViews();
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_View^ Macad::Occt::V3d_Viewer::DefinedView()
{
    Handle(::V3d_View) _result = ((::V3d_Viewer*)_NativeInstance)->DefinedView();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::V3d_View::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::InitActiveLights()
{
    ((::V3d_Viewer*)_NativeInstance)->InitActiveLights();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::MoreActiveLights()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->MoreActiveLights();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::NextActiveLights()
{
    ((::V3d_Viewer*)_NativeInstance)->NextActiveLights();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_Viewer::ActiveLight()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_Viewer*)_NativeInstance)->ActiveLight();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::InitDefinedLights()
{
    ((::V3d_Viewer*)_NativeInstance)->InitDefinedLights();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Viewer::MoreDefinedLights()
{
    bool _result = ((::V3d_Viewer*)_NativeInstance)->MoreDefinedLights();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Viewer::NextDefinedLights()
{
    ((::V3d_Viewer*)_NativeInstance)->NextDefinedLights();
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_CLight^ Macad::Occt::V3d_Viewer::DefinedLight()
{
    Handle(::Graphic3d_CLight) _result = ((::V3d_Viewer*)_NativeInstance)->DefinedLight();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_CLight::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Viewer::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::V3d_Viewer*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Viewer::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::V3d_Viewer*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_Viewer^ Macad::Occt::V3d_Viewer::CreateDowncasted(::V3d_Viewer* instance)
{
    return gcnew Macad::Occt::V3d_Viewer( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_CircularGrid
//---------------------------------------------------------------------

Macad::Occt::V3d_CircularGrid::V3d_CircularGrid(Macad::Occt::V3d_Viewer^ aViewer, Macad::Occt::Quantity_Color^ aColor, Macad::Occt::Quantity_Color^ aTenthColor)
    : Macad::Occt::Aspect_CircularGrid(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_CircularGrid((::V3d_Viewer*)aViewer->NativeInstance, *(::Quantity_Color*)aColor->NativeInstance, *(::Quantity_Color*)aTenthColor->NativeInstance);
    System::GC::KeepAlive(aViewer);
    System::GC::KeepAlive(aColor);
    System::GC::KeepAlive(aTenthColor);
}

void Macad::Occt::V3d_CircularGrid::SetColors(Macad::Occt::Quantity_Color^ aColor, Macad::Occt::Quantity_Color^ aTenthColor)
{
    ((::V3d_CircularGrid*)_NativeInstance)->SetColors(*(::Quantity_Color*)aColor->NativeInstance, *(::Quantity_Color*)aTenthColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aColor);
    System::GC::KeepAlive(aTenthColor);
}

void Macad::Occt::V3d_CircularGrid::Display()
{
    ((::V3d_CircularGrid*)_NativeInstance)->Display();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_CircularGrid::Erase()
{
    ((::V3d_CircularGrid*)_NativeInstance)->Erase();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_CircularGrid::IsDisplayed()
{
    bool _result = ((::V3d_CircularGrid*)_NativeInstance)->IsDisplayed();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_CircularGrid::GraphicValues(double% Radius, double% OffSet)
{
    pin_ptr<double> pp_Radius = &Radius;
    pin_ptr<double> pp_OffSet = &OffSet;
    ((::V3d_CircularGrid*)_NativeInstance)->GraphicValues(*(double*)pp_Radius, *(double*)pp_OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_CircularGrid::SetGraphicValues(double Radius, double OffSet)
{
    ((::V3d_CircularGrid*)_NativeInstance)->SetGraphicValues(Radius, OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_CircularGrid::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::V3d_CircularGrid*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_CircularGrid::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::V3d_CircularGrid*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_CircularGrid^ Macad::Occt::V3d_CircularGrid::CreateDowncasted(::V3d_CircularGrid* instance)
{
    return gcnew Macad::Occt::V3d_CircularGrid( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_PositionLight
//---------------------------------------------------------------------

Macad::Occt::V3d_PositionLight^ Macad::Occt::V3d_PositionLight::CreateDowncasted(::V3d_PositionLight* instance)
{
    if( instance == nullptr )
        return nullptr;
    
    if (instance->IsKind(STANDARD_TYPE(::V3d_DirectionalLight)))
        return Macad::Occt::V3d_DirectionalLight::CreateDowncasted((::V3d_DirectionalLight*)instance);
    if (instance->IsKind(STANDARD_TYPE(::V3d_PositionalLight)))
        return Macad::Occt::V3d_PositionalLight::CreateDowncasted((::V3d_PositionalLight*)instance);
    if (instance->IsKind(STANDARD_TYPE(::V3d_SpotLight)))
        return Macad::Occt::V3d_SpotLight::CreateDowncasted((::V3d_SpotLight*)instance);
    
    return gcnew Macad::Occt::V3d_PositionLight( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_DirectionalLight
//---------------------------------------------------------------------

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::V3d_TypeOfOrientation theDirection, Macad::Occt::Quantity_Color^ theColor, bool theIsHeadlight)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_DirectionalLight((::V3d_TypeOfOrientation)theDirection, *(::Quantity_Color*)theColor->NativeInstance, theIsHeadlight);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::V3d_TypeOfOrientation theDirection, Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_DirectionalLight((::V3d_TypeOfOrientation)theDirection, *(::Quantity_Color*)theColor->NativeInstance, false);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::V3d_TypeOfOrientation theDirection)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_DirectionalLight((::V3d_TypeOfOrientation)theDirection, Quantity_NOC_WHITE, false);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight()
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_DirectionalLight(V3d_XposYposZpos, Quantity_NOC_WHITE, false);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::Dir theDirection, Macad::Occt::Quantity_Color^ theColor, bool theIsHeadlight)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Dir> pp_theDirection = &theDirection;
    NativeInstance = new ::V3d_DirectionalLight(*(gp_Dir*)pp_theDirection, *(::Quantity_Color*)theColor->NativeInstance, theIsHeadlight);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::Dir theDirection, Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Dir> pp_theDirection = &theDirection;
    NativeInstance = new ::V3d_DirectionalLight(*(gp_Dir*)pp_theDirection, *(::Quantity_Color*)theColor->NativeInstance, false);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_DirectionalLight::V3d_DirectionalLight(Macad::Occt::Dir theDirection)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Dir> pp_theDirection = &theDirection;
    NativeInstance = new ::V3d_DirectionalLight(*(gp_Dir*)pp_theDirection, Quantity_NOC_WHITE, false);
}

void Macad::Occt::V3d_DirectionalLight::SetDirection(Macad::Occt::V3d_TypeOfOrientation theDirection)
{
    ((::V3d_DirectionalLight*)_NativeInstance)->SetDirection((::V3d_TypeOfOrientation)theDirection);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_DirectionalLight^ Macad::Occt::V3d_DirectionalLight::CreateDowncasted(::V3d_DirectionalLight* instance)
{
    return gcnew Macad::Occt::V3d_DirectionalLight( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_RectangularGrid
//---------------------------------------------------------------------

Macad::Occt::V3d_RectangularGrid::V3d_RectangularGrid(Macad::Occt::V3d_Viewer^ aViewer, Macad::Occt::Quantity_Color^ aColor, Macad::Occt::Quantity_Color^ aTenthColor)
    : Macad::Occt::Aspect_RectangularGrid(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_RectangularGrid((::V3d_Viewer*)aViewer->NativeInstance, *(::Quantity_Color*)aColor->NativeInstance, *(::Quantity_Color*)aTenthColor->NativeInstance);
    System::GC::KeepAlive(aViewer);
    System::GC::KeepAlive(aColor);
    System::GC::KeepAlive(aTenthColor);
}

void Macad::Occt::V3d_RectangularGrid::SetColors(Macad::Occt::Quantity_Color^ aColor, Macad::Occt::Quantity_Color^ aTenthColor)
{
    ((::V3d_RectangularGrid*)_NativeInstance)->SetColors(*(::Quantity_Color*)aColor->NativeInstance, *(::Quantity_Color*)aTenthColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(aColor);
    System::GC::KeepAlive(aTenthColor);
}

void Macad::Occt::V3d_RectangularGrid::Display()
{
    ((::V3d_RectangularGrid*)_NativeInstance)->Display();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_RectangularGrid::Erase()
{
    ((::V3d_RectangularGrid*)_NativeInstance)->Erase();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_RectangularGrid::IsDisplayed()
{
    bool _result = ((::V3d_RectangularGrid*)_NativeInstance)->IsDisplayed();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_RectangularGrid::GraphicValues(double% XSize, double% YSize, double% OffSet)
{
    pin_ptr<double> pp_XSize = &XSize;
    pin_ptr<double> pp_YSize = &YSize;
    pin_ptr<double> pp_OffSet = &OffSet;
    ((::V3d_RectangularGrid*)_NativeInstance)->GraphicValues(*(double*)pp_XSize, *(double*)pp_YSize, *(double*)pp_OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_RectangularGrid::SetGraphicValues(double XSize, double YSize, double OffSet)
{
    ((::V3d_RectangularGrid*)_NativeInstance)->SetGraphicValues(XSize, YSize, OffSet);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_RectangularGrid::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::V3d_RectangularGrid*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_RectangularGrid::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::V3d_RectangularGrid*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_RectangularGrid^ Macad::Occt::V3d_RectangularGrid::CreateDowncasted(::V3d_RectangularGrid* instance)
{
    return gcnew Macad::Occt::V3d_RectangularGrid( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_Trihedron
//---------------------------------------------------------------------

Macad::Occt::V3d_Trihedron::V3d_Trihedron()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Trihedron();
}

bool Macad::Occt::V3d_Trihedron::IsWireframe()
{
    bool _result = ((::V3d_Trihedron*)_NativeInstance)->IsWireframe();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Trihedron::SetWireframe(bool theAsWireframe)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetWireframe(theAsWireframe);
    System::GC::KeepAlive(this);
}

Macad::Occt::Graphic3d_TransformPers^ Macad::Occt::V3d_Trihedron::TransformPersistence()
{
    Handle(::Graphic3d_TransformPers) _result = ((::V3d_Trihedron*)_NativeInstance)->TransformPersistence();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_TransformPers::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Trihedron::SetPosition(Macad::Occt::Aspect_TypeOfTriedronPosition thePosition)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetPosition((::Aspect_TypeOfTriedronPosition)thePosition);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_Trihedron::Scale()
{
    double _result = ((::V3d_Trihedron*)_NativeInstance)->Scale();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Trihedron::SetScale(double theScale)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetScale(theScale);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_Trihedron::SizeRatio()
{
    double _result = ((::V3d_Trihedron*)_NativeInstance)->SizeRatio();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Trihedron::SetSizeRatio(double theRatio)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetSizeRatio(theRatio);
    System::GC::KeepAlive(this);
}

double Macad::Occt::V3d_Trihedron::ArrowDiameter()
{
    double _result = ((::V3d_Trihedron*)_NativeInstance)->ArrowDiameter();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Trihedron::SetArrowDiameter(double theDiam)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetArrowDiameter(theDiam);
    System::GC::KeepAlive(this);
}

int Macad::Occt::V3d_Trihedron::NbFacets()
{
    int _result = ((::V3d_Trihedron*)_NativeInstance)->NbFacets();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::V3d_Trihedron::SetNbFacets(int theNbFacets)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetNbFacets(theNbFacets);
    System::GC::KeepAlive(this);
}

Macad::Occt::Prs3d_TextAspect^ Macad::Occt::V3d_Trihedron::LabelAspect(Macad::Occt::V3d_TypeOfAxe theAxis)
{
    Handle(::Prs3d_TextAspect) _result = ((::V3d_Trihedron*)_NativeInstance)->LabelAspect((::V3d_TypeOfAxe)theAxis);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Prs3d_TextAspect::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Trihedron::SetLabelsColor(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetLabelsColor(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

void Macad::Occt::V3d_Trihedron::SetLabelsColor(Macad::Occt::Quantity_Color^ theColor)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetLabelsColor(*(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::Prs3d_ShadingAspect^ Macad::Occt::V3d_Trihedron::ArrowAspect(Macad::Occt::V3d_TypeOfAxe theAxis)
{
    Handle(::Prs3d_ShadingAspect) _result = ((::V3d_Trihedron*)_NativeInstance)->ArrowAspect((::V3d_TypeOfAxe)theAxis);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Prs3d_ShadingAspect::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Trihedron::SetArrowsColor(Macad::Occt::Quantity_Color^ theXColor, Macad::Occt::Quantity_Color^ theYColor, Macad::Occt::Quantity_Color^ theZColor)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetArrowsColor(*(::Quantity_Color*)theXColor->NativeInstance, *(::Quantity_Color*)theYColor->NativeInstance, *(::Quantity_Color*)theZColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theXColor);
    System::GC::KeepAlive(theYColor);
    System::GC::KeepAlive(theZColor);
}

Macad::Occt::Prs3d_ShadingAspect^ Macad::Occt::V3d_Trihedron::OriginAspect()
{
    Handle(::Prs3d_ShadingAspect) _result = ((::V3d_Trihedron*)_NativeInstance)->OriginAspect();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Prs3d_ShadingAspect::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::V3d_Trihedron::Label(Macad::Occt::V3d_TypeOfAxe theAxis)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = (::TCollection_AsciiString)((::V3d_Trihedron*)_NativeInstance)->Label((::V3d_TypeOfAxe)theAxis);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::V3d_Trihedron::SetLabels(Macad::Occt::TCollection_AsciiString^ theX, Macad::Occt::TCollection_AsciiString^ theY, Macad::Occt::TCollection_AsciiString^ theZ)
{
    ((::V3d_Trihedron*)_NativeInstance)->SetLabels(*(::TCollection_AsciiString*)theX->NativeInstance, *(::TCollection_AsciiString*)theY->NativeInstance, *(::TCollection_AsciiString*)theZ->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theX);
    System::GC::KeepAlive(theY);
    System::GC::KeepAlive(theZ);
}

void Macad::Occt::V3d_Trihedron::Display(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_Trihedron*)_NativeInstance)->Display(Handle(::V3d_View)(theView->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

void Macad::Occt::V3d_Trihedron::Erase()
{
    ((::V3d_Trihedron*)_NativeInstance)->Erase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Trihedron::DumpJson(System::IO::TextWriter^ theOStream, int theDepth)
{
    std::ostringstream oss_theOStream;
    ((::V3d_Trihedron*)_NativeInstance)->DumpJson(oss_theOStream, theDepth);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Trihedron::DumpJson(System::IO::TextWriter^ theOStream)
{
    std::ostringstream oss_theOStream;
    ((::V3d_Trihedron*)_NativeInstance)->DumpJson(oss_theOStream, -1);
    theOStream->Write(gcnew System::String(oss_theOStream.str().c_str()));
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_Trihedron^ Macad::Occt::V3d_Trihedron::CreateDowncasted(::V3d_Trihedron* instance)
{
    return gcnew Macad::Occt::V3d_Trihedron( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_Plane
//---------------------------------------------------------------------

Macad::Occt::V3d_Plane::V3d_Plane(double theA, double theB, double theC, double theD)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Plane(theA, theB, theC, theD);
}

Macad::Occt::V3d_Plane::V3d_Plane(double theA, double theB, double theC)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Plane(theA, theB, theC, 0.);
}

Macad::Occt::V3d_Plane::V3d_Plane(double theA, double theB)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Plane(theA, theB, 1., 0.);
}

Macad::Occt::V3d_Plane::V3d_Plane(double theA)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Plane(theA, 0., 1., 0.);
}

Macad::Occt::V3d_Plane::V3d_Plane()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_Plane(0., 0., 1., 0.);
}

void Macad::Occt::V3d_Plane::SetPlane(double theA, double theB, double theC, double theD)
{
    ((::V3d_Plane*)_NativeInstance)->SetPlane(theA, theB, theC, theD);
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Plane::Display(Macad::Occt::V3d_View^ theView, Macad::Occt::Quantity_Color^ theColor)
{
    ((::V3d_Plane*)_NativeInstance)->Display(Handle(::V3d_View)(theView->NativeInstance), *(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
    System::GC::KeepAlive(theColor);
}

void Macad::Occt::V3d_Plane::Display(Macad::Occt::V3d_View^ theView)
{
    ((::V3d_Plane*)_NativeInstance)->Display(Handle(::V3d_View)(theView->NativeInstance), Quantity_NOC_GRAY);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theView);
}

void Macad::Occt::V3d_Plane::Erase()
{
    ((::V3d_Plane*)_NativeInstance)->Erase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::V3d_Plane::Plane(double% theA, double% theB, double% theC, double% theD)
{
    pin_ptr<double> pp_theA = &theA;
    pin_ptr<double> pp_theB = &theB;
    pin_ptr<double> pp_theC = &theC;
    pin_ptr<double> pp_theD = &theD;
    ((::V3d_Plane*)_NativeInstance)->Plane(*(double*)pp_theA, *(double*)pp_theB, *(double*)pp_theC, *(double*)pp_theD);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::V3d_Plane::IsDisplayed()
{
    bool _result = ((::V3d_Plane*)_NativeInstance)->IsDisplayed();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Graphic3d_ClipPlane^ Macad::Occt::V3d_Plane::ClipPlane()
{
    Handle(::Graphic3d_ClipPlane) _result = ((::V3d_Plane*)_NativeInstance)->ClipPlane();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Graphic3d_ClipPlane::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::V3d_Plane^ Macad::Occt::V3d_Plane::CreateDowncasted(::V3d_Plane* instance)
{
    return gcnew Macad::Occt::V3d_Plane( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_PositionalLight
//---------------------------------------------------------------------

Macad::Occt::V3d_PositionalLight::V3d_PositionalLight(Macad::Occt::Pnt thePos, Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    NativeInstance = new ::V3d_PositionalLight(*(gp_Pnt*)pp_thePos, *(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_PositionalLight::V3d_PositionalLight(Macad::Occt::Pnt thePos)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    NativeInstance = new ::V3d_PositionalLight(*(gp_Pnt*)pp_thePos, Quantity_NOC_WHITE);
}

Macad::Occt::V3d_PositionalLight^ Macad::Occt::V3d_PositionalLight::CreateDowncasted(::V3d_PositionalLight* instance)
{
    return gcnew Macad::Occt::V3d_PositionalLight( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_SpotLight
//---------------------------------------------------------------------

Macad::Occt::V3d_SpotLight::V3d_SpotLight(Macad::Occt::Pnt thePos, Macad::Occt::V3d_TypeOfOrientation theDirection, Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    NativeInstance = new ::V3d_SpotLight(*(gp_Pnt*)pp_thePos, (::V3d_TypeOfOrientation)theDirection, *(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_SpotLight::V3d_SpotLight(Macad::Occt::Pnt thePos, Macad::Occt::V3d_TypeOfOrientation theDirection)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    NativeInstance = new ::V3d_SpotLight(*(gp_Pnt*)pp_thePos, (::V3d_TypeOfOrientation)theDirection, Quantity_NOC_WHITE);
}

Macad::Occt::V3d_SpotLight::V3d_SpotLight(Macad::Occt::Pnt thePos)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    NativeInstance = new ::V3d_SpotLight(*(gp_Pnt*)pp_thePos, V3d_XnegYnegZpos, Quantity_NOC_WHITE);
}

Macad::Occt::V3d_SpotLight::V3d_SpotLight(Macad::Occt::Pnt thePos, Macad::Occt::Dir theDirection, Macad::Occt::Quantity_Color^ theColor)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    pin_ptr<Macad::Occt::Dir> pp_theDirection = &theDirection;
    NativeInstance = new ::V3d_SpotLight(*(gp_Pnt*)pp_thePos, *(gp_Dir*)pp_theDirection, *(::Quantity_Color*)theColor->NativeInstance);
    System::GC::KeepAlive(theColor);
}

Macad::Occt::V3d_SpotLight::V3d_SpotLight(Macad::Occt::Pnt thePos, Macad::Occt::Dir theDirection)
    : Macad::Occt::V3d_PositionLight(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::Pnt> pp_thePos = &thePos;
    pin_ptr<Macad::Occt::Dir> pp_theDirection = &theDirection;
    NativeInstance = new ::V3d_SpotLight(*(gp_Pnt*)pp_thePos, *(gp_Dir*)pp_theDirection, Quantity_NOC_WHITE);
}

void Macad::Occt::V3d_SpotLight::SetDirection(Macad::Occt::V3d_TypeOfOrientation theOrientation)
{
    ((::V3d_SpotLight*)_NativeInstance)->SetDirection((::V3d_TypeOfOrientation)theOrientation);
    System::GC::KeepAlive(this);
}

Macad::Occt::V3d_SpotLight^ Macad::Occt::V3d_SpotLight::CreateDowncasted(::V3d_SpotLight* instance)
{
    return gcnew Macad::Occt::V3d_SpotLight( instance );
}



//---------------------------------------------------------------------
//  Class  V3d_UnMapped
//---------------------------------------------------------------------

Macad::Occt::V3d_UnMapped::V3d_UnMapped()
    : Macad::Occt::Standard_DomainError(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::V3d_UnMapped();
}

Macad::Occt::V3d_UnMapped::V3d_UnMapped(System::String^ theMessage)
    : Macad::Occt::Standard_DomainError(BaseClass::InitMode::Uninitialized)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    NativeInstance = new ::V3d_UnMapped(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
}

Macad::Occt::V3d_UnMapped::V3d_UnMapped(System::String^ theMessage, System::String^ theStackTrace)
    : Macad::Occt::Standard_DomainError(BaseClass::InitMode::Uninitialized)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    const char* sz_theStackTrace = (char*)(void*)Marshal::StringToHGlobalAnsi(theStackTrace);
    NativeInstance = new ::V3d_UnMapped(sz_theMessage, sz_theStackTrace);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theStackTrace);
}

void Macad::Occt::V3d_UnMapped::Raise(System::String^ theMessage)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    ::V3d_UnMapped::Raise(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
}

void Macad::Occt::V3d_UnMapped::Raise()
{
    ::V3d_UnMapped::Raise("");
}

Macad::Occt::V3d_UnMapped^ Macad::Occt::V3d_UnMapped::NewInstance(System::String^ theMessage)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    Handle(::V3d_UnMapped) _result = ::V3d_UnMapped::NewInstance(sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_UnMapped::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_UnMapped^ Macad::Occt::V3d_UnMapped::NewInstance()
{
    Handle(::V3d_UnMapped) _result = ::V3d_UnMapped::NewInstance("");
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_UnMapped::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_UnMapped^ Macad::Occt::V3d_UnMapped::NewInstance(System::String^ theMessage, System::String^ theStackTrace)
{
    const char* sz_theMessage = (char*)(void*)Marshal::StringToHGlobalAnsi(theMessage);
    const char* sz_theStackTrace = (char*)(void*)Marshal::StringToHGlobalAnsi(theStackTrace);
    Handle(::V3d_UnMapped) _result = ::V3d_UnMapped::NewInstance(sz_theMessage, sz_theStackTrace);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theMessage);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_theStackTrace);
    return _result.IsNull() ? nullptr : Macad::Occt::V3d_UnMapped::CreateDowncasted(_result.get());
}

Macad::Occt::V3d_UnMapped^ Macad::Occt::V3d_UnMapped::CreateDowncasted(::V3d_UnMapped* instance)
{
    return gcnew Macad::Occt::V3d_UnMapped( instance );
}


