// Generated wrapper code for package BOPAlgo

#include "OcctPCH.h"
#include "BOPAlgo.h"

using namespace System::Runtime::InteropServices; // for class Marshal

#include "BRepAlgoAPI.h"
#include "NCollection.h"
#include "Message.h"
#include "TopoDS.h"
#include "TopTools.h"
#include "BRepTools.h"
#include "TopAbs.h"
#include "BRepFeat.h"
#include "Bnd.h"
#include "gp.h"


//---------------------------------------------------------------------
//  Class  BOPAlgo_Options
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_Options::BOPAlgo_Options()
    : Macad::Occt::BaseClass<::BOPAlgo_Options>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Options();
}

Macad::Occt::BOPAlgo_Options::BOPAlgo_Options(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BaseClass<::BOPAlgo_Options>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Options(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

Macad::Occt::NCollection_BaseAllocator^ Macad::Occt::BOPAlgo_Options::Allocator()
{
    Handle(::NCollection_BaseAllocator) _result = ((::BOPAlgo_Options*)_NativeInstance)->Allocator();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::NCollection_BaseAllocator::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_Options::Clear()
{
    ((::BOPAlgo_Options*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Options::HasErrors()
{
    bool _result = ((::BOPAlgo_Options*)_NativeInstance)->HasErrors();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BOPAlgo_Options::HasWarnings()
{
    bool _result = ((::BOPAlgo_Options*)_NativeInstance)->HasWarnings();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::Message_Report^ Macad::Occt::BOPAlgo_Options::GetReport()
{
    Handle(::Message_Report) _result = ((::BOPAlgo_Options*)_NativeInstance)->GetReport();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::Message_Report::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_Options::DumpErrors(System::IO::TextWriter^ theOS)
{
    std::ostringstream oss_theOS;
    ((::BOPAlgo_Options*)_NativeInstance)->DumpErrors(oss_theOS);
    theOS->Write(gcnew System::String(oss_theOS.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_Options::DumpWarnings(System::IO::TextWriter^ theOS)
{
    std::ostringstream oss_theOS;
    ((::BOPAlgo_Options*)_NativeInstance)->DumpWarnings(oss_theOS);
    theOS->Write(gcnew System::String(oss_theOS.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_Options::ClearWarnings()
{
    ((::BOPAlgo_Options*)_NativeInstance)->ClearWarnings();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Options::GetParallelMode()
{
    bool _result = ::BOPAlgo_Options::GetParallelMode();
    return _result;
}

void Macad::Occt::BOPAlgo_Options::SetParallelMode(bool theNewMode)
{
    ::BOPAlgo_Options::SetParallelMode(theNewMode);
}

void Macad::Occt::BOPAlgo_Options::SetRunParallel(bool theFlag)
{
    ((::BOPAlgo_Options*)_NativeInstance)->SetRunParallel(theFlag);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Options::RunParallel()
{
    bool _result = ((::BOPAlgo_Options*)_NativeInstance)->RunParallel();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BOPAlgo_Options::SetFuzzyValue(double theFuzz)
{
    ((::BOPAlgo_Options*)_NativeInstance)->SetFuzzyValue(theFuzz);
    System::GC::KeepAlive(this);
}

double Macad::Occt::BOPAlgo_Options::FuzzyValue()
{
    double _result = ((::BOPAlgo_Options*)_NativeInstance)->FuzzyValue();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BOPAlgo_Options::SetUseOBB(bool theUseOBB)
{
    ((::BOPAlgo_Options*)_NativeInstance)->SetUseOBB(theUseOBB);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Options::UseOBB()
{
    bool _result = ((::BOPAlgo_Options*)_NativeInstance)->UseOBB();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_Algo
//---------------------------------------------------------------------

void Macad::Occt::BOPAlgo_Algo::Perform(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_Algo*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BOPAlgo_Algo::Perform()
{
    ((::BOPAlgo_Algo*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_BuilderShape
//---------------------------------------------------------------------

Macad::Occt::TopoDS_Shape^ Macad::Occt::BOPAlgo_BuilderShape::Shape()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BOPAlgo_BuilderShape*)_NativeInstance)->Shape();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BOPAlgo_BuilderShape::Modified(Macad::Occt::TopoDS_Shape^ theS)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BOPAlgo_BuilderShape*)_NativeInstance)->Modified(*(::TopoDS_Shape*)theS->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theS);
    return _return;
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BOPAlgo_BuilderShape::Generated(Macad::Occt::TopoDS_Shape^ theS)
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BOPAlgo_BuilderShape*)_NativeInstance)->Generated(*(::TopoDS_Shape*)theS->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theS);
    return _return;
}

bool Macad::Occt::BOPAlgo_BuilderShape::IsDeleted(Macad::Occt::TopoDS_Shape^ theS)
{
    bool _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->IsDeleted(*(::TopoDS_Shape*)theS->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theS);
    return _result;
}

bool Macad::Occt::BOPAlgo_BuilderShape::HasModified()
{
    bool _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->HasModified();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BOPAlgo_BuilderShape::HasGenerated()
{
    bool _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->HasGenerated();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::BOPAlgo_BuilderShape::HasDeleted()
{
    bool _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->HasDeleted();
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::BRepTools_History^ Macad::Occt::BOPAlgo_BuilderShape::History()
{
    Handle(::BRepTools_History) _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->History();
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::BRepTools_History::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_BuilderShape::SetToFillHistory(bool theHistFlag)
{
    ((::BOPAlgo_BuilderShape*)_NativeInstance)->SetToFillHistory(theHistFlag);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_BuilderShape::HasHistory()
{
    bool _result = ((::BOPAlgo_BuilderShape*)_NativeInstance)->HasHistory();
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_Builder
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_Builder::BOPAlgo_Builder()
    : Macad::Occt::BOPAlgo_BuilderShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Builder();
}

Macad::Occt::BOPAlgo_Builder::BOPAlgo_Builder(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BOPAlgo_BuilderShape(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Builder(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BOPAlgo_Builder::Clear()
{
    ((::BOPAlgo_Builder*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_Builder::AddArgument(Macad::Occt::TopoDS_Shape^ theShape)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->AddArgument(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
}

void Macad::Occt::BOPAlgo_Builder::SetArguments(Macad::Occt::TopTools_ListOfShape^ theLS)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->SetArguments(*(::TopTools_ListOfShape*)theLS->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLS);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BOPAlgo_Builder::Arguments()
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BOPAlgo_Builder*)_NativeInstance)->Arguments();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_Builder::SetNonDestructive(bool theFlag)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->SetNonDestructive(theFlag);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Builder::NonDestructive()
{
    bool _result = ((::BOPAlgo_Builder*)_NativeInstance)->NonDestructive();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BOPAlgo_Builder::SetGlue(Macad::Occt::BOPAlgo_GlueEnum theGlue)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->SetGlue((::BOPAlgo_GlueEnum)theGlue);
    System::GC::KeepAlive(this);
}

Macad::Occt::BOPAlgo_GlueEnum Macad::Occt::BOPAlgo_Builder::Glue()
{
    ::BOPAlgo_GlueEnum _result = ((::BOPAlgo_Builder*)_NativeInstance)->Glue();
    auto _return = (Macad::Occt::BOPAlgo_GlueEnum)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_Builder::SetCheckInverted(bool theCheck)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->SetCheckInverted(theCheck);
    System::GC::KeepAlive(this);
}

bool Macad::Occt::BOPAlgo_Builder::CheckInverted()
{
    bool _result = ((::BOPAlgo_Builder*)_NativeInstance)->CheckInverted();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::BOPAlgo_Builder::Perform(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BOPAlgo_Builder::Perform()
{
    ((::BOPAlgo_Builder*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_Builder::BuildBOP(Macad::Occt::TopTools_ListOfShape^ theObjects, Macad::Occt::TopAbs_State theObjState, Macad::Occt::TopTools_ListOfShape^ theTools, Macad::Occt::TopAbs_State theToolsState, Macad::Occt::Message_ProgressRange^ theRange, Macad::Occt::Message_Report^ theReport)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->BuildBOP(*(::TopTools_ListOfShape*)theObjects->NativeInstance, (::TopAbs_State)theObjState, *(::TopTools_ListOfShape*)theTools->NativeInstance, (::TopAbs_State)theToolsState, *(::Message_ProgressRange*)theRange->NativeInstance, Handle(::Message_Report)(theReport->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theObjects);
    System::GC::KeepAlive(theTools);
    System::GC::KeepAlive(theRange);
    System::GC::KeepAlive(theReport);
}

void Macad::Occt::BOPAlgo_Builder::BuildBOP(Macad::Occt::TopTools_ListOfShape^ theObjects, Macad::Occt::TopAbs_State theObjState, Macad::Occt::TopTools_ListOfShape^ theTools, Macad::Occt::TopAbs_State theToolsState, Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->BuildBOP(*(::TopTools_ListOfShape*)theObjects->NativeInstance, (::TopAbs_State)theObjState, *(::TopTools_ListOfShape*)theTools->NativeInstance, (::TopAbs_State)theToolsState, *(::Message_ProgressRange*)theRange->NativeInstance, nullptr);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theObjects);
    System::GC::KeepAlive(theTools);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BOPAlgo_Builder::BuildBOP(Macad::Occt::TopTools_ListOfShape^ theObjects, Macad::Occt::TopTools_ListOfShape^ theTools, Macad::Occt::BOPAlgo_Operation theOperation, Macad::Occt::Message_ProgressRange^ theRange, Macad::Occt::Message_Report^ theReport)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->BuildBOP(*(::TopTools_ListOfShape*)theObjects->NativeInstance, *(::TopTools_ListOfShape*)theTools->NativeInstance, (::BOPAlgo_Operation)theOperation, *(::Message_ProgressRange*)theRange->NativeInstance, Handle(::Message_Report)(theReport->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theObjects);
    System::GC::KeepAlive(theTools);
    System::GC::KeepAlive(theRange);
    System::GC::KeepAlive(theReport);
}

void Macad::Occt::BOPAlgo_Builder::BuildBOP(Macad::Occt::TopTools_ListOfShape^ theObjects, Macad::Occt::TopTools_ListOfShape^ theTools, Macad::Occt::BOPAlgo_Operation theOperation, Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_Builder*)_NativeInstance)->BuildBOP(*(::TopTools_ListOfShape*)theObjects->NativeInstance, *(::TopTools_ListOfShape*)theTools->NativeInstance, (::BOPAlgo_Operation)theOperation, *(::Message_ProgressRange*)theRange->NativeInstance, nullptr);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theObjects);
    System::GC::KeepAlive(theTools);
    System::GC::KeepAlive(theRange);
}

Macad::Occt::TopTools_DataMapOfShapeListOfShape^ Macad::Occt::BOPAlgo_Builder::Images()
{
    ::TopTools_DataMapOfShapeListOfShape* _result = new ::TopTools_DataMapOfShapeListOfShape();
    *_result = (::TopTools_DataMapOfShapeListOfShape)((::BOPAlgo_Builder*)_NativeInstance)->Images();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_DataMapOfShapeListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_DataMapOfShapeListOfShape^ Macad::Occt::BOPAlgo_Builder::Origins()
{
    ::TopTools_DataMapOfShapeListOfShape* _result = new ::TopTools_DataMapOfShapeListOfShape();
    *_result = (::TopTools_DataMapOfShapeListOfShape)((::BOPAlgo_Builder*)_NativeInstance)->Origins();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_DataMapOfShapeListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TopTools_DataMapOfShapeShape^ Macad::Occt::BOPAlgo_Builder::ShapesSD()
{
    ::TopTools_DataMapOfShapeShape* _result = new ::TopTools_DataMapOfShapeShape();
    *_result = (::TopTools_DataMapOfShapeShape)((::BOPAlgo_Builder*)_NativeInstance)->ShapesSD();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_DataMapOfShapeShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_ToolsProvider
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_ToolsProvider::BOPAlgo_ToolsProvider()
    : Macad::Occt::BOPAlgo_Builder(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_ToolsProvider();
}

Macad::Occt::BOPAlgo_ToolsProvider::BOPAlgo_ToolsProvider(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BOPAlgo_Builder(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_ToolsProvider(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BOPAlgo_ToolsProvider::Clear()
{
    ((::BOPAlgo_ToolsProvider*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_ToolsProvider::AddTool(Macad::Occt::TopoDS_Shape^ theShape)
{
    ((::BOPAlgo_ToolsProvider*)_NativeInstance)->AddTool(*(::TopoDS_Shape*)theShape->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShape);
}

void Macad::Occt::BOPAlgo_ToolsProvider::SetTools(Macad::Occt::TopTools_ListOfShape^ theShapes)
{
    ((::BOPAlgo_ToolsProvider*)_NativeInstance)->SetTools(*(::TopTools_ListOfShape*)theShapes->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theShapes);
}

Macad::Occt::TopTools_ListOfShape^ Macad::Occt::BOPAlgo_ToolsProvider::Tools()
{
    ::TopTools_ListOfShape* _result = new ::TopTools_ListOfShape();
    *_result = (::TopTools_ListOfShape)((::BOPAlgo_ToolsProvider*)_NativeInstance)->Tools();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopTools_ListOfShape(_result);
    System::GC::KeepAlive(this);
    return _return;
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_BOP
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_BOP::BOPAlgo_BOP()
    : Macad::Occt::BOPAlgo_ToolsProvider(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_BOP();
}

Macad::Occt::BOPAlgo_BOP::BOPAlgo_BOP(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BOPAlgo_ToolsProvider(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_BOP(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BOPAlgo_BOP::Clear()
{
    ((::BOPAlgo_BOP*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_BOP::SetOperation(Macad::Occt::BOPAlgo_Operation theOperation)
{
    ((::BOPAlgo_BOP*)_NativeInstance)->SetOperation((::BOPAlgo_Operation)theOperation);
    System::GC::KeepAlive(this);
}

Macad::Occt::BOPAlgo_Operation Macad::Occt::BOPAlgo_BOP::Operation()
{
    ::BOPAlgo_Operation _result = ((::BOPAlgo_BOP*)_NativeInstance)->Operation();
    auto _return = (Macad::Occt::BOPAlgo_Operation)_result;
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_BOP::Perform(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_BOP*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BOPAlgo_BOP::Perform()
{
    ((::BOPAlgo_BOP*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_CellsBuilder
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_CellsBuilder::BOPAlgo_CellsBuilder()
    : Macad::Occt::BOPAlgo_Builder(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_CellsBuilder();
}

Macad::Occt::BOPAlgo_CellsBuilder::BOPAlgo_CellsBuilder(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BOPAlgo_Builder(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_CellsBuilder(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BOPAlgo_CellsBuilder::Clear()
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddToResult(Macad::Occt::TopTools_ListOfShape^ theLSToTake, Macad::Occt::TopTools_ListOfShape^ theLSToAvoid, int theMaterial, bool theUpdate)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddToResult(*(::TopTools_ListOfShape*)theLSToTake->NativeInstance, *(::TopTools_ListOfShape*)theLSToAvoid->NativeInstance, theMaterial, theUpdate);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLSToTake);
    System::GC::KeepAlive(theLSToAvoid);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddToResult(Macad::Occt::TopTools_ListOfShape^ theLSToTake, Macad::Occt::TopTools_ListOfShape^ theLSToAvoid, int theMaterial)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddToResult(*(::TopTools_ListOfShape*)theLSToTake->NativeInstance, *(::TopTools_ListOfShape*)theLSToAvoid->NativeInstance, theMaterial, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLSToTake);
    System::GC::KeepAlive(theLSToAvoid);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddToResult(Macad::Occt::TopTools_ListOfShape^ theLSToTake, Macad::Occt::TopTools_ListOfShape^ theLSToAvoid)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddToResult(*(::TopTools_ListOfShape*)theLSToTake->NativeInstance, *(::TopTools_ListOfShape*)theLSToAvoid->NativeInstance, 0, false);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLSToTake);
    System::GC::KeepAlive(theLSToAvoid);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddAllToResult(int theMaterial, bool theUpdate)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddAllToResult(theMaterial, theUpdate);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddAllToResult(int theMaterial)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddAllToResult(theMaterial, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_CellsBuilder::AddAllToResult()
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->AddAllToResult(0, false);
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_CellsBuilder::RemoveFromResult(Macad::Occt::TopTools_ListOfShape^ theLSToTake, Macad::Occt::TopTools_ListOfShape^ theLSToAvoid)
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->RemoveFromResult(*(::TopTools_ListOfShape*)theLSToTake->NativeInstance, *(::TopTools_ListOfShape*)theLSToAvoid->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theLSToTake);
    System::GC::KeepAlive(theLSToAvoid);
}

void Macad::Occt::BOPAlgo_CellsBuilder::RemoveAllFromResult()
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->RemoveAllFromResult();
    System::GC::KeepAlive(this);
}

void Macad::Occt::BOPAlgo_CellsBuilder::RemoveInternalBoundaries()
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->RemoveInternalBoundaries();
    System::GC::KeepAlive(this);
}

Macad::Occt::TopoDS_Shape^ Macad::Occt::BOPAlgo_CellsBuilder::GetAllParts()
{
    ::TopoDS_Shape* _result = new ::TopoDS_Shape();
    *_result = (::TopoDS_Shape)((::BOPAlgo_CellsBuilder*)_NativeInstance)->GetAllParts();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TopoDS_Shape(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::BOPAlgo_CellsBuilder::MakeContainers()
{
    ((::BOPAlgo_CellsBuilder*)_NativeInstance)->MakeContainers();
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_Splitter
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_Splitter::BOPAlgo_Splitter()
    : Macad::Occt::BOPAlgo_ToolsProvider(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Splitter();
}

Macad::Occt::BOPAlgo_Splitter::BOPAlgo_Splitter(Macad::Occt::NCollection_BaseAllocator^ theAllocator)
    : Macad::Occt::BOPAlgo_ToolsProvider(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Splitter(Handle(::NCollection_BaseAllocator)(theAllocator->NativeInstance));
    System::GC::KeepAlive(theAllocator);
}

void Macad::Occt::BOPAlgo_Splitter::Perform(Macad::Occt::Message_ProgressRange^ theRange)
{
    ((::BOPAlgo_Splitter*)_NativeInstance)->Perform(*(::Message_ProgressRange*)theRange->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theRange);
}

void Macad::Occt::BOPAlgo_Splitter::Perform()
{
    ((::BOPAlgo_Splitter*)_NativeInstance)->Perform(::Message_ProgressRange());
    System::GC::KeepAlive(this);
}



//---------------------------------------------------------------------
//  Class  BOPAlgo_Tools
//---------------------------------------------------------------------

Macad::Occt::BOPAlgo_Tools::BOPAlgo_Tools()
    : Macad::Occt::BaseClass<::BOPAlgo_Tools>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::BOPAlgo_Tools();
}

int Macad::Occt::BOPAlgo_Tools::EdgesToWires(Macad::Occt::TopoDS_Shape^ theEdges, Macad::Occt::TopoDS_Shape^ theWires, bool theShared, double theAngTol)
{
    int _result = ::BOPAlgo_Tools::EdgesToWires(*(::TopoDS_Shape*)theEdges->NativeInstance, *(::TopoDS_Shape*)theWires->NativeInstance, theShared, theAngTol);
    System::GC::KeepAlive(theEdges);
    System::GC::KeepAlive(theWires);
    return _result;
}

int Macad::Occt::BOPAlgo_Tools::EdgesToWires(Macad::Occt::TopoDS_Shape^ theEdges, Macad::Occt::TopoDS_Shape^ theWires, bool theShared)
{
    int _result = ::BOPAlgo_Tools::EdgesToWires(*(::TopoDS_Shape*)theEdges->NativeInstance, *(::TopoDS_Shape*)theWires->NativeInstance, theShared, 1.0E-8);
    System::GC::KeepAlive(theEdges);
    System::GC::KeepAlive(theWires);
    return _result;
}

int Macad::Occt::BOPAlgo_Tools::EdgesToWires(Macad::Occt::TopoDS_Shape^ theEdges, Macad::Occt::TopoDS_Shape^ theWires)
{
    int _result = ::BOPAlgo_Tools::EdgesToWires(*(::TopoDS_Shape*)theEdges->NativeInstance, *(::TopoDS_Shape*)theWires->NativeInstance, false, 1.0E-8);
    System::GC::KeepAlive(theEdges);
    System::GC::KeepAlive(theWires);
    return _result;
}

bool Macad::Occt::BOPAlgo_Tools::WiresToFaces(Macad::Occt::TopoDS_Shape^ theWires, Macad::Occt::TopoDS_Shape^ theFaces, double theAngTol)
{
    bool _result = ::BOPAlgo_Tools::WiresToFaces(*(::TopoDS_Shape*)theWires->NativeInstance, *(::TopoDS_Shape*)theFaces->NativeInstance, theAngTol);
    System::GC::KeepAlive(theWires);
    System::GC::KeepAlive(theFaces);
    return _result;
}

bool Macad::Occt::BOPAlgo_Tools::WiresToFaces(Macad::Occt::TopoDS_Shape^ theWires, Macad::Occt::TopoDS_Shape^ theFaces)
{
    bool _result = ::BOPAlgo_Tools::WiresToFaces(*(::TopoDS_Shape*)theWires->NativeInstance, *(::TopoDS_Shape*)theFaces->NativeInstance, 1.0E-8);
    System::GC::KeepAlive(theWires);
    System::GC::KeepAlive(theFaces);
    return _result;
}

void Macad::Occt::BOPAlgo_Tools::IntersectVertices(Macad::Occt::TopTools_IndexedDataMapOfShapeReal^ theVertices, double theFuzzyValue, Macad::Occt::TopTools_ListOfListOfShape^ theChains)
{
    ::BOPAlgo_Tools::IntersectVertices(*(::TopTools_IndexedDataMapOfShapeReal*)theVertices->NativeInstance, theFuzzyValue, *(::TopTools_ListOfListOfShape*)theChains->NativeInstance);
    System::GC::KeepAlive(theVertices);
    System::GC::KeepAlive(theChains);
}

bool Macad::Occt::BOPAlgo_Tools::TrsfToPoint(Macad::Occt::Bnd_Box^ theBox1, Macad::Occt::Bnd_Box^ theBox2, Macad::Occt::Trsf% theTrsf, Macad::Occt::Pnt thePoint, double theCriteria)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    pin_ptr<Macad::Occt::Pnt> pp_thePoint = &thePoint;
    bool _result = ::BOPAlgo_Tools::TrsfToPoint(*(::Bnd_Box*)theBox1->NativeInstance, *(::Bnd_Box*)theBox2->NativeInstance, *(gp_Trsf*)pp_theTrsf, *(gp_Pnt*)pp_thePoint, theCriteria);
    System::GC::KeepAlive(theBox1);
    System::GC::KeepAlive(theBox2);
    return _result;
}

bool Macad::Occt::BOPAlgo_Tools::TrsfToPoint(Macad::Occt::Bnd_Box^ theBox1, Macad::Occt::Bnd_Box^ theBox2, Macad::Occt::Trsf% theTrsf, Macad::Occt::Pnt thePoint)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    pin_ptr<Macad::Occt::Pnt> pp_thePoint = &thePoint;
    bool _result = ::BOPAlgo_Tools::TrsfToPoint(*(::Bnd_Box*)theBox1->NativeInstance, *(::Bnd_Box*)theBox2->NativeInstance, *(gp_Trsf*)pp_theTrsf, *(gp_Pnt*)pp_thePoint, 1.0E+5);
    System::GC::KeepAlive(theBox1);
    System::GC::KeepAlive(theBox2);
    return _result;
}

bool Macad::Occt::BOPAlgo_Tools::TrsfToPoint(Macad::Occt::Bnd_Box^ theBox1, Macad::Occt::Bnd_Box^ theBox2, Macad::Occt::Trsf% theTrsf)
{
    pin_ptr<Macad::Occt::Trsf> pp_theTrsf = &theTrsf;
    bool _result = ::BOPAlgo_Tools::TrsfToPoint(*(::Bnd_Box*)theBox1->NativeInstance, *(::Bnd_Box*)theBox2->NativeInstance, *(gp_Trsf*)pp_theTrsf, ::gp_Pnt(0., 0., 0.), 1.0E+5);
    System::GC::KeepAlive(theBox1);
    System::GC::KeepAlive(theBox2);
    return _result;
}


