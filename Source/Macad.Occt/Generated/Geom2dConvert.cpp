// Generated wrapper code for package Geom2dConvert

#include "OcctPCH.h"
#include "Geom2dConvert.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "NCollection.h"
#include "Geom2d.h"
#include "Convert.h"
#include "TColStd.h"
#include "gp.h"
#include "Adaptor2d.h"
#include "GeomAbs.h"


//---------------------------------------------------------------------
//  Class  Geom2dConvert_SequenceOfPPoint
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_SequenceOfPPoint::Geom2dConvert_SequenceOfPPoint()
    : Macad::Occt::BaseClass<::Geom2dConvert_SequenceOfPPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_SequenceOfPPoint();
}

Macad::Occt::Geom2dConvert_SequenceOfPPoint::Geom2dConvert_SequenceOfPPoint(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::Geom2dConvert_SequenceOfPPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_SequenceOfPPoint(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

int Macad::Occt::Geom2dConvert_SequenceOfPPoint::Size()
{
    int _result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Size();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Geom2dConvert_SequenceOfPPoint::Length()
{
    int _result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Geom2dConvert_SequenceOfPPoint::Lower()
{
    int _result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Lower();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::Geom2dConvert_SequenceOfPPoint::Upper()
{
    int _result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Upper();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Geom2dConvert_SequenceOfPPoint::IsEmpty()
{
    bool _result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Reverse()
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Reverse();
    System::GC::KeepAlive(this);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Exchange(int I, int J)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Exchange(I, J);
    System::GC::KeepAlive(this);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Clear(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Clear(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Clear()
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Clear(0L);
    System::GC::KeepAlive(this);
}

Macad::Occt::Geom2dConvert_SequenceOfPPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::Assign(Macad::Occt::Geom2dConvert_SequenceOfPPoint^ theOther)
{
    ::Geom2dConvert_SequenceOfPPoint* _result = new ::Geom2dConvert_SequenceOfPPoint();
    *_result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Assign(*(::Geom2dConvert_SequenceOfPPoint*)theOther->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_SequenceOfPPoint(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _return;
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Remove(Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator^ thePosition)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Remove(*(::Geom2dConvert_SequenceOfPPoint::Iterator*)thePosition->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Append(Macad::Occt::Geom2dConvert_PPoint^ theItem)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Append(*(::Geom2dConvert_PPoint*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Prepend(Macad::Occt::Geom2dConvert_PPoint^ theItem)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Prepend(*(::Geom2dConvert_PPoint*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::InsertBefore(int theIndex, Macad::Occt::Geom2dConvert_PPoint^ theItem)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->InsertBefore(theIndex, *(::Geom2dConvert_PPoint*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::InsertAfter(Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator^ thePosition, Macad::Occt::Geom2dConvert_PPoint^ theItem)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->InsertAfter(*(::Geom2dConvert_SequenceOfPPoint::Iterator*)thePosition->NativeInstance, *(::Geom2dConvert_PPoint*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(thePosition);
    System::GC::KeepAlive(theItem);
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Split(int theIndex, Macad::Occt::Geom2dConvert_SequenceOfPPoint^ theSeq)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Split(theIndex, *(::Geom2dConvert_SequenceOfPPoint*)theSeq->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theSeq);
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::First()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = (::Geom2dConvert_PPoint)((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->First();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::ChangeFirst()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->ChangeFirst();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::Last()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = (::Geom2dConvert_PPoint)((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Last();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::ChangeLast()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->ChangeLast();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::Value(int theIndex)
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = (::Geom2dConvert_PPoint)((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->Value(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::ChangeValue(int theIndex)
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->ChangeValue(theIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::SetValue(int theIndex, Macad::Occt::Geom2dConvert_PPoint^ theItem)
{
    ((::Geom2dConvert_SequenceOfPPoint*)_NativeInstance)->SetValue(theIndex, *(::Geom2dConvert_PPoint*)theItem->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theItem);
}

System::Collections::Generic::IEnumerator<Macad::Occt::Geom2dConvert_PPoint^>^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::GetEnumerator()
{
    return gcnew IndexEnumerator<Macad::Occt::Geom2dConvert_PPoint^>(this, Lower(), Upper());
}

System::Collections::IEnumerator^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::GetEnumerator2()
{
    return gcnew IndexEnumerator<Macad::Occt::Geom2dConvert_PPoint^>(this, Lower(), Upper());
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_SequenceOfPPoint::Iterator
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::Iterator()
    : Macad::Occt::BaseClass<::Geom2dConvert_SequenceOfPPoint::Iterator>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_SequenceOfPPoint::Iterator();
}

bool Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::More()
{
    bool _result = ((::Geom2dConvert_SequenceOfPPoint::Iterator*)_NativeInstance)->More();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::Next()
{
    ((::Geom2dConvert_SequenceOfPPoint::Iterator*)_NativeInstance)->Next();
    System::GC::KeepAlive(this);
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::Value()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = (::Geom2dConvert_PPoint)((::Geom2dConvert_SequenceOfPPoint::Iterator*)_NativeInstance)->Value();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::Geom2dConvert_PPoint^ Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::ChangeValue()
{
    ::Geom2dConvert_PPoint* _result = new ::Geom2dConvert_PPoint();
    *_result = ((::Geom2dConvert_SequenceOfPPoint::Iterator*)_NativeInstance)->ChangeValue();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::Geom2dConvert_PPoint(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::IsEqual(Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator^ theOther)
{
    bool _result = ((::Geom2dConvert_SequenceOfPPoint::Iterator*)_NativeInstance)->IsEqual(*(::Geom2dConvert_SequenceOfPPoint::Iterator*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
    return _result;
}

bool Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::Equals(System::Object^ obj)
{
    if(obj == nullptr)
    {
        return false;
    }
    if(ReferenceEquals(this, obj))
    {
        return true;
    }
    System::Type^ myType = Macad::Occt::Geom2dConvert_SequenceOfPPoint::Iterator::GetType();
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
//  Class  Geom2dConvert
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert::Geom2dConvert()
    : Macad::Occt::BaseClass<::Geom2dConvert>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert();
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::SplitBSplineCurve(Macad::Occt::Geom2d_BSplineCurve^ C, int FromK1, int ToK2, bool SameOrientation)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::SplitBSplineCurve(Handle(::Geom2d_BSplineCurve)(C->NativeInstance), FromK1, ToK2, SameOrientation);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::SplitBSplineCurve(Macad::Occt::Geom2d_BSplineCurve^ C, int FromK1, int ToK2)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::SplitBSplineCurve(Handle(::Geom2d_BSplineCurve)(C->NativeInstance), FromK1, ToK2, true);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::SplitBSplineCurve(Macad::Occt::Geom2d_BSplineCurve^ C, double FromU1, double ToU2, double ParametricTolerance, bool SameOrientation)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::SplitBSplineCurve(Handle(::Geom2d_BSplineCurve)(C->NativeInstance), FromU1, ToU2, ParametricTolerance, SameOrientation);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::SplitBSplineCurve(Macad::Occt::Geom2d_BSplineCurve^ C, double FromU1, double ToU2, double ParametricTolerance)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::SplitBSplineCurve(Handle(::Geom2d_BSplineCurve)(C->NativeInstance), FromU1, ToU2, ParametricTolerance, true);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::CurveToBSplineCurve(Macad::Occt::Geom2d_Curve^ C, Macad::Occt::Convert_ParameterisationType Parameterisation)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::CurveToBSplineCurve(Handle(::Geom2d_Curve)(C->NativeInstance), (::Convert_ParameterisationType)Parameterisation);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert::CurveToBSplineCurve(Macad::Occt::Geom2d_Curve^ C)
{
    Handle(::Geom2d_BSplineCurve) _result = ::Geom2dConvert::CurveToBSplineCurve(Handle(::Geom2d_Curve)(C->NativeInstance), Convert_TgtThetaOver2);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(C);
    return _return;
}

void Macad::Occt::Geom2dConvert::C0BSplineToC1BSplineCurve(Macad::Occt::Geom2d_BSplineCurve^ BS, double Tolerance)
{
    Handle(::Geom2d_BSplineCurve) h_BS = BS->NativeInstance;
    ::Geom2dConvert::C0BSplineToC1BSplineCurve(h_BS, Tolerance);
    BS->NativeInstance = h_BS.get();
    System::GC::KeepAlive(BS);
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_PPoint
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_PPoint::Geom2dConvert_PPoint()
    : Macad::Occt::BaseClass<::Geom2dConvert_PPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_PPoint();
}

Macad::Occt::Geom2dConvert_PPoint::Geom2dConvert_PPoint(double theParameter, Macad::Occt::XY thePoint, Macad::Occt::XY theD1)
    : Macad::Occt::BaseClass<::Geom2dConvert_PPoint>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<Macad::Occt::XY> pp_thePoint = &thePoint;
    pin_ptr<Macad::Occt::XY> pp_theD1 = &theD1;
    _NativeInstance = new ::Geom2dConvert_PPoint(theParameter, *(gp_XY*)pp_thePoint, *(gp_XY*)pp_theD1);
}

Macad::Occt::Geom2dConvert_PPoint::Geom2dConvert_PPoint(double theParameter, Macad::Occt::Adaptor2d_Curve2d^ theAdaptor)
    : Macad::Occt::BaseClass<::Geom2dConvert_PPoint>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_PPoint(theParameter, *(::Adaptor2d_Curve2d*)theAdaptor->NativeInstance);
    System::GC::KeepAlive(theAdaptor);
}

double Macad::Occt::Geom2dConvert_PPoint::Dist(Macad::Occt::Geom2dConvert_PPoint^ theOth)
{
    double _result = ((::Geom2dConvert_PPoint*)_NativeInstance)->Dist(*(::Geom2dConvert_PPoint*)theOth->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOth);
    return _result;
}

double Macad::Occt::Geom2dConvert_PPoint::Parameter()
{
    double _result = ((::Geom2dConvert_PPoint*)_NativeInstance)->Parameter();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::XY Macad::Occt::Geom2dConvert_PPoint::Point()
{
    ::gp_XY _nativeResult = ((::Geom2dConvert_PPoint*)_NativeInstance)->Point();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::XY Macad::Occt::Geom2dConvert_PPoint::D1()
{
    ::gp_XY _nativeResult = ((::Geom2dConvert_PPoint*)_NativeInstance)->D1();
    auto _return = Macad::Occt::XY(_nativeResult);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Geom2dConvert_PPoint::SetD1(Macad::Occt::XY theD1)
{
    pin_ptr<Macad::Occt::XY> pp_theD1 = &theD1;
    ((::Geom2dConvert_PPoint*)_NativeInstance)->SetD1(*(gp_XY*)pp_theD1);
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_ApproxArcsSegments
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_ApproxArcsSegments::Geom2dConvert_ApproxArcsSegments(Macad::Occt::Adaptor2d_Curve2d^ theCurve, double theTolerance, double theAngleTol)
    : Macad::Occt::BaseClass<::Geom2dConvert_ApproxArcsSegments>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_ApproxArcsSegments(*(::Adaptor2d_Curve2d*)theCurve->NativeInstance, theTolerance, theAngleTol);
    System::GC::KeepAlive(theCurve);
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_ApproxCurve
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_ApproxCurve::Geom2dConvert_ApproxCurve(Macad::Occt::Geom2d_Curve^ Curve, double Tol2d, Macad::Occt::GeomAbs_Shape Order, int MaxSegments, int MaxDegree)
    : Macad::Occt::BaseClass<::Geom2dConvert_ApproxCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_ApproxCurve(Handle(::Geom2d_Curve)(Curve->NativeInstance), Tol2d, (::GeomAbs_Shape)Order, MaxSegments, MaxDegree);
    System::GC::KeepAlive(Curve);
}

Macad::Occt::Geom2dConvert_ApproxCurve::Geom2dConvert_ApproxCurve(Macad::Occt::Adaptor2d_Curve2d^ Curve, double Tol2d, Macad::Occt::GeomAbs_Shape Order, int MaxSegments, int MaxDegree)
    : Macad::Occt::BaseClass<::Geom2dConvert_ApproxCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_ApproxCurve(Handle(::Adaptor2d_Curve2d)(Curve->NativeInstance), Tol2d, (::GeomAbs_Shape)Order, MaxSegments, MaxDegree);
    System::GC::KeepAlive(Curve);
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert_ApproxCurve::Curve()
{
    Handle(::Geom2d_BSplineCurve) _result = ((::Geom2dConvert_ApproxCurve*)_NativeInstance)->Curve();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::Geom2dConvert_ApproxCurve::IsDone()
{
    bool _result = ((::Geom2dConvert_ApproxCurve*)_NativeInstance)->IsDone();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::Geom2dConvert_ApproxCurve::HasResult()
{
    bool _result = ((::Geom2dConvert_ApproxCurve*)_NativeInstance)->HasResult();
    System::GC::KeepAlive(this);
    return _result;
}

double Macad::Occt::Geom2dConvert_ApproxCurve::MaxError()
{
    double _result = ((::Geom2dConvert_ApproxCurve*)_NativeInstance)->MaxError();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Geom2dConvert_ApproxCurve::Dump(System::IO::TextWriter^ o)
{
    std::ostringstream oss_o;
    ((::Geom2dConvert_ApproxCurve*)_NativeInstance)->Dump(oss_o);
    o->Write(gcnew System::String(oss_o.str().c_str()));
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_BSplineCurveKnotSplitting
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_BSplineCurveKnotSplitting::Geom2dConvert_BSplineCurveKnotSplitting(Macad::Occt::Geom2d_BSplineCurve^ BasisCurve, int ContinuityRange)
    : Macad::Occt::BaseClass<::Geom2dConvert_BSplineCurveKnotSplitting>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_BSplineCurveKnotSplitting(Handle(::Geom2d_BSplineCurve)(BasisCurve->NativeInstance), ContinuityRange);
    System::GC::KeepAlive(BasisCurve);
}

int Macad::Occt::Geom2dConvert_BSplineCurveKnotSplitting::NbSplits()
{
    int _result = ((::Geom2dConvert_BSplineCurveKnotSplitting*)_NativeInstance)->NbSplits();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::Geom2dConvert_BSplineCurveKnotSplitting::Splitting(Macad::Occt::TColStd_Array1OfInteger^ SplitValues)
{
    ((::Geom2dConvert_BSplineCurveKnotSplitting*)_NativeInstance)->Splitting(*(::TColStd_Array1OfInteger*)SplitValues->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(SplitValues);
}

int Macad::Occt::Geom2dConvert_BSplineCurveKnotSplitting::SplitValue(int Index)
{
    int _result = ((::Geom2dConvert_BSplineCurveKnotSplitting*)_NativeInstance)->SplitValue(Index);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_BSplineCurveToBezierCurve
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_BSplineCurveToBezierCurve::Geom2dConvert_BSplineCurveToBezierCurve(Macad::Occt::Geom2d_BSplineCurve^ BasisCurve)
    : Macad::Occt::BaseClass<::Geom2dConvert_BSplineCurveToBezierCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_BSplineCurveToBezierCurve(Handle(::Geom2d_BSplineCurve)(BasisCurve->NativeInstance));
    System::GC::KeepAlive(BasisCurve);
}

Macad::Occt::Geom2dConvert_BSplineCurveToBezierCurve::Geom2dConvert_BSplineCurveToBezierCurve(Macad::Occt::Geom2d_BSplineCurve^ BasisCurve, double U1, double U2, double ParametricTolerance)
    : Macad::Occt::BaseClass<::Geom2dConvert_BSplineCurveToBezierCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_BSplineCurveToBezierCurve(Handle(::Geom2d_BSplineCurve)(BasisCurve->NativeInstance), U1, U2, ParametricTolerance);
    System::GC::KeepAlive(BasisCurve);
}

Macad::Occt::Geom2d_BezierCurve^ Macad::Occt::Geom2dConvert_BSplineCurveToBezierCurve::Arc(int Index)
{
    Handle(::Geom2d_BezierCurve) _result = ((::Geom2dConvert_BSplineCurveToBezierCurve*)_NativeInstance)->Arc(Index);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BezierCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Geom2dConvert_BSplineCurveToBezierCurve::Knots(Macad::Occt::TColStd_Array1OfReal^ TKnots)
{
    ((::Geom2dConvert_BSplineCurveToBezierCurve*)_NativeInstance)->Knots(*(::TColStd_Array1OfReal*)TKnots->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(TKnots);
}

int Macad::Occt::Geom2dConvert_BSplineCurveToBezierCurve::NbArcs()
{
    int _result = ((::Geom2dConvert_BSplineCurveToBezierCurve*)_NativeInstance)->NbArcs();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  Geom2dConvert_CompCurveToBSplineCurve
//---------------------------------------------------------------------

Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Geom2dConvert_CompCurveToBSplineCurve(Macad::Occt::Convert_ParameterisationType Parameterisation)
    : Macad::Occt::BaseClass<::Geom2dConvert_CompCurveToBSplineCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_CompCurveToBSplineCurve((::Convert_ParameterisationType)Parameterisation);
}

Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Geom2dConvert_CompCurveToBSplineCurve()
    : Macad::Occt::BaseClass<::Geom2dConvert_CompCurveToBSplineCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_CompCurveToBSplineCurve(Convert_TgtThetaOver2);
}

Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Geom2dConvert_CompCurveToBSplineCurve(Macad::Occt::Geom2d_BoundedCurve^ BasisCurve, Macad::Occt::Convert_ParameterisationType Parameterisation)
    : Macad::Occt::BaseClass<::Geom2dConvert_CompCurveToBSplineCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_CompCurveToBSplineCurve(Handle(::Geom2d_BoundedCurve)(BasisCurve->NativeInstance), (::Convert_ParameterisationType)Parameterisation);
    System::GC::KeepAlive(BasisCurve);
}

Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Geom2dConvert_CompCurveToBSplineCurve(Macad::Occt::Geom2d_BoundedCurve^ BasisCurve)
    : Macad::Occt::BaseClass<::Geom2dConvert_CompCurveToBSplineCurve>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::Geom2dConvert_CompCurveToBSplineCurve(Handle(::Geom2d_BoundedCurve)(BasisCurve->NativeInstance), Convert_TgtThetaOver2);
    System::GC::KeepAlive(BasisCurve);
}

bool Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Add(Macad::Occt::Geom2d_BoundedCurve^ NewCurve, double Tolerance, bool After)
{
    bool _result = ((::Geom2dConvert_CompCurveToBSplineCurve*)_NativeInstance)->Add(Handle(::Geom2d_BoundedCurve)(NewCurve->NativeInstance), Tolerance, After);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(NewCurve);
    return _result;
}

bool Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Add(Macad::Occt::Geom2d_BoundedCurve^ NewCurve, double Tolerance)
{
    bool _result = ((::Geom2dConvert_CompCurveToBSplineCurve*)_NativeInstance)->Add(Handle(::Geom2d_BoundedCurve)(NewCurve->NativeInstance), Tolerance, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(NewCurve);
    return _result;
}

Macad::Occt::Geom2d_BSplineCurve^ Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::BSplineCurve()
{
    Handle(::Geom2d_BSplineCurve) _result = ((::Geom2dConvert_CompCurveToBSplineCurve*)_NativeInstance)->BSplineCurve();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Geom2d_BSplineCurve::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::Geom2dConvert_CompCurveToBSplineCurve::Clear()
{
    ((::Geom2dConvert_CompCurveToBSplineCurve*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}


