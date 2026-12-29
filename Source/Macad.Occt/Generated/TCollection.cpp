// Generated wrapper code for package TCollection

#include "OcctPCH.h"
#include "TCollection.h"

using namespace System::Runtime::InteropServices; // for class Marshal



//---------------------------------------------------------------------
//  Class  TCollection_ExtendedString
//---------------------------------------------------------------------

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString()
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString();
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(System::String^ astring, bool isMultiByte)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    const char* sz_astring = (char*)(void*)Marshal::StringToHGlobalAnsi(astring);
    _NativeInstance = new ::TCollection_ExtendedString(sz_astring, isMultiByte);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_astring);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(System::String^ astring)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<const wchar_t> pp_astring = PtrToStringChars(astring);
    _NativeInstance = new ::TCollection_ExtendedString((Standard_ExtString)pp_astring);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(char aChar)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString(aChar);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(int value)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString(value);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(double value)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString(value);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(Macad::Occt::TCollection_AsciiString^ astring, bool isMultiByte)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString(*(::TCollection_AsciiString*)astring->NativeInstance, isMultiByte);
    System::GC::KeepAlive(astring);
}

Macad::Occt::TCollection_ExtendedString::TCollection_ExtendedString(Macad::Occt::TCollection_AsciiString^ astring)
    : Macad::Occt::BaseClass<::TCollection_ExtendedString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_ExtendedString(*(::TCollection_AsciiString*)astring->NativeInstance, true);
    System::GC::KeepAlive(astring);
}

void Macad::Occt::TCollection_ExtendedString::AssignCat(Macad::Occt::TCollection_ExtendedString^ other)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->AssignCat(*(::TCollection_ExtendedString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

Macad::Occt::TCollection_ExtendedString^ Macad::Occt::TCollection_ExtendedString::Cat(Macad::Occt::TCollection_ExtendedString^ other)
{
    ::TCollection_ExtendedString* _result = new ::TCollection_ExtendedString();
    *_result = ((::TCollection_ExtendedString*)_NativeInstance)->Cat(*(::TCollection_ExtendedString*)other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_ExtendedString(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _return;
}

void Macad::Occt::TCollection_ExtendedString::Clear()
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_ExtendedString::Copy(Macad::Occt::TCollection_ExtendedString^ fromwhere)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Copy(*(::TCollection_ExtendedString*)fromwhere->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(fromwhere);
}

void Macad::Occt::TCollection_ExtendedString::Swap(Macad::Occt::TCollection_ExtendedString^ theOther)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Swap(*(::TCollection_ExtendedString*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

void Macad::Occt::TCollection_ExtendedString::Insert(int where, Macad::Occt::TCollection_ExtendedString^ what)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Insert(where, *(::TCollection_ExtendedString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

bool Macad::Occt::TCollection_ExtendedString::IsEmpty()
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsEqual(System::String^ other)
{
    pin_ptr<const wchar_t> pp_other = PtrToStringChars(other);
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsEqual((Standard_ExtString)pp_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsEqual(Macad::Occt::TCollection_ExtendedString^ other)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsEqual(*(::TCollection_ExtendedString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsDifferent(System::String^ other)
{
    pin_ptr<const wchar_t> pp_other = PtrToStringChars(other);
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsDifferent((Standard_ExtString)pp_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsDifferent(Macad::Occt::TCollection_ExtendedString^ other)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsDifferent(*(::TCollection_ExtendedString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsLess(System::String^ other)
{
    pin_ptr<const wchar_t> pp_other = PtrToStringChars(other);
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsLess((Standard_ExtString)pp_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsLess(Macad::Occt::TCollection_ExtendedString^ other)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsLess(*(::TCollection_ExtendedString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsGreater(System::String^ other)
{
    pin_ptr<const wchar_t> pp_other = PtrToStringChars(other);
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsGreater((Standard_ExtString)pp_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsGreater(Macad::Occt::TCollection_ExtendedString^ other)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsGreater(*(::TCollection_ExtendedString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::StartsWith(Macad::Occt::TCollection_ExtendedString^ theStartString)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->StartsWith(*(::TCollection_ExtendedString*)theStartString->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theStartString);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::EndsWith(Macad::Occt::TCollection_ExtendedString^ theEndString)
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->EndsWith(*(::TCollection_ExtendedString*)theEndString->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theEndString);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsAscii()
{
    bool _result = ((::TCollection_ExtendedString*)_NativeInstance)->IsAscii();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_ExtendedString::Length()
{
    int _result = ((::TCollection_ExtendedString*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_ExtendedString::Print(System::IO::TextWriter^ astream)
{
    std::ostringstream oss_astream;
    ((::TCollection_ExtendedString*)_NativeInstance)->Print(oss_astream);
    astream->Write(gcnew System::String(oss_astream.str().c_str()));
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_ExtendedString::Remove(int where, int ahowmany)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Remove(where, ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_ExtendedString::Remove(int where)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Remove(where, 1);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_ExtendedString::Search(Macad::Occt::TCollection_ExtendedString^ what)
{
    int _result = ((::TCollection_ExtendedString*)_NativeInstance)->Search(*(::TCollection_ExtendedString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

int Macad::Occt::TCollection_ExtendedString::SearchFromEnd(Macad::Occt::TCollection_ExtendedString^ what)
{
    int _result = ((::TCollection_ExtendedString*)_NativeInstance)->SearchFromEnd(*(::TCollection_ExtendedString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

void Macad::Occt::TCollection_ExtendedString::SetValue(int where, Macad::Occt::TCollection_ExtendedString^ what)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->SetValue(where, *(::TCollection_ExtendedString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

Macad::Occt::TCollection_ExtendedString^ Macad::Occt::TCollection_ExtendedString::Split(int where)
{
    ::TCollection_ExtendedString* _result = new ::TCollection_ExtendedString();
    *_result = ((::TCollection_ExtendedString*)_NativeInstance)->Split(where);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_ExtendedString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_ExtendedString^ Macad::Occt::TCollection_ExtendedString::Token(System::String^ separators, int whichone)
{
    ::TCollection_ExtendedString* _result = new ::TCollection_ExtendedString();
    pin_ptr<const wchar_t> pp_separators = PtrToStringChars(separators);
    *_result = ((::TCollection_ExtendedString*)_NativeInstance)->Token((Standard_ExtString)pp_separators, whichone);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_ExtendedString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_ExtendedString^ Macad::Occt::TCollection_ExtendedString::Token(System::String^ separators)
{
    ::TCollection_ExtendedString* _result = new ::TCollection_ExtendedString();
    pin_ptr<const wchar_t> pp_separators = PtrToStringChars(separators);
    *_result = ((::TCollection_ExtendedString*)_NativeInstance)->Token((Standard_ExtString)pp_separators, 1);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_ExtendedString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

System::String^ Macad::Occt::TCollection_ExtendedString::ToExtString()
{
    Standard_ExtString _result = ((::TCollection_ExtendedString*)_NativeInstance)->ToExtString();
    auto _return = gcnew System::String((const wchar_t *)_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TCollection_ExtendedString::Trunc(int ahowmany)
{
    ((::TCollection_ExtendedString*)_NativeInstance)->Trunc(ahowmany);
    System::GC::KeepAlive(this);
}

long long unsigned int Macad::Occt::TCollection_ExtendedString::HashCode()
{
    long long unsigned int _result = ((::TCollection_ExtendedString*)_NativeInstance)->HashCode();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_ExtendedString::IsEqual(Macad::Occt::TCollection_ExtendedString^ theString1, Macad::Occt::TCollection_ExtendedString^ theString2)
{
    bool _result = ::TCollection_ExtendedString::IsEqual(*(::TCollection_ExtendedString*)theString1->NativeInstance, *(::TCollection_ExtendedString*)theString2->NativeInstance);
    System::GC::KeepAlive(theString1);
    System::GC::KeepAlive(theString2);
    return _result;
}

int Macad::Occt::TCollection_ExtendedString::ToUTF8CString(char% theCString)
{
    pin_ptr<char> pp_theCString = &theCString;
    char* p_theCString = (char*)theCString;
    int _result = ((::TCollection_ExtendedString*)_NativeInstance)->ToUTF8CString(p_theCString);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_ExtendedString::LengthOfCString()
{
    int _result = ((::TCollection_ExtendedString*)_NativeInstance)->LengthOfCString();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_ExtendedString::GetHashCode()
{
    int _result = (int)std::hash<::TCollection_ExtendedString>{}(*NativeInstance);
    System::GC::KeepAlive(this);
    return _result;
}



//---------------------------------------------------------------------
//  Class  TCollection_AsciiString
//---------------------------------------------------------------------

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString()
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString();
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(System::String^ message)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    const char* sz_message = (char*)(void*)Marshal::StringToHGlobalAnsi(message);
    _NativeInstance = new ::TCollection_AsciiString(sz_message);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_message);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(System::String^ message, int aLen)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    const char* sz_message = (char*)(void*)Marshal::StringToHGlobalAnsi(message);
    _NativeInstance = new ::TCollection_AsciiString(sz_message, aLen);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_message);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(int length, char filler)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(length, filler);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(int value)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(value);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(double value)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(value);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(Macad::Occt::TCollection_AsciiString^ astring, char message)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(*(::TCollection_AsciiString*)astring->NativeInstance, message);
    System::GC::KeepAlive(astring);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(Macad::Occt::TCollection_AsciiString^ astring, Macad::Occt::TCollection_AsciiString^ message)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(*(::TCollection_AsciiString*)astring->NativeInstance, *(::TCollection_AsciiString*)message->NativeInstance);
    System::GC::KeepAlive(astring);
    System::GC::KeepAlive(message);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(Macad::Occt::TCollection_ExtendedString^ astring, char replaceNonAscii)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(*(::TCollection_ExtendedString*)astring->NativeInstance, replaceNonAscii);
    System::GC::KeepAlive(astring);
}

Macad::Occt::TCollection_AsciiString::TCollection_AsciiString(Macad::Occt::TCollection_ExtendedString^ astring)
    : Macad::Occt::BaseClass<::TCollection_AsciiString>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection_AsciiString(*(::TCollection_ExtendedString*)astring->NativeInstance, 0);
    System::GC::KeepAlive(astring);
}

void Macad::Occt::TCollection_AsciiString::AssignCat(char other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->AssignCat(other);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::AssignCat(int other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->AssignCat(other);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::AssignCat(double other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->AssignCat(other);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::AssignCat(Macad::Occt::TCollection_AsciiString^ other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->AssignCat(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_AsciiString::Capitalize()
{
    ((::TCollection_AsciiString*)_NativeInstance)->Capitalize();
    System::GC::KeepAlive(this);
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Cat(char other)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Cat(other);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Cat(int other)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Cat(other);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Cat(double other)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Cat(other);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Cat(Macad::Occt::TCollection_AsciiString^ other)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Cat(*(::TCollection_AsciiString*)other->NativeInstance);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _return;
}

void Macad::Occt::TCollection_AsciiString::Center(int Width, char Filler)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Center(Width, Filler);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::ChangeAll(char aChar, char NewChar, bool CaseSensitive)
{
    ((::TCollection_AsciiString*)_NativeInstance)->ChangeAll(aChar, NewChar, CaseSensitive);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::ChangeAll(char aChar, char NewChar)
{
    ((::TCollection_AsciiString*)_NativeInstance)->ChangeAll(aChar, NewChar, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Clear()
{
    ((::TCollection_AsciiString*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Copy(System::String^ fromwhere)
{
    const char* sz_fromwhere = (char*)(void*)Marshal::StringToHGlobalAnsi(fromwhere);
    ((::TCollection_AsciiString*)_NativeInstance)->Copy(sz_fromwhere);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_fromwhere);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Copy(Macad::Occt::TCollection_AsciiString^ fromwhere)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Copy(*(::TCollection_AsciiString*)fromwhere->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(fromwhere);
}

void Macad::Occt::TCollection_AsciiString::Swap(Macad::Occt::TCollection_AsciiString^ theOther)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Swap(*(::TCollection_AsciiString*)theOther->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theOther);
}

int Macad::Occt::TCollection_AsciiString::FirstLocationInSet(Macad::Occt::TCollection_AsciiString^ Set, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->FirstLocationInSet(*(::TCollection_AsciiString*)Set->NativeInstance, FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Set);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::FirstLocationNotInSet(Macad::Occt::TCollection_AsciiString^ Set, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->FirstLocationNotInSet(*(::TCollection_AsciiString*)Set->NativeInstance, FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Set);
    return _result;
}

void Macad::Occt::TCollection_AsciiString::Insert(int where, char what)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Insert(where, what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Insert(int where, Macad::Occt::TCollection_AsciiString^ what)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Insert(where, *(::TCollection_AsciiString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

void Macad::Occt::TCollection_AsciiString::InsertAfter(int Index, Macad::Occt::TCollection_AsciiString^ other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->InsertAfter(Index, *(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_AsciiString::InsertBefore(int Index, Macad::Occt::TCollection_AsciiString^ other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->InsertBefore(Index, *(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

bool Macad::Occt::TCollection_AsciiString::IsEmpty()
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsEqual(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsEqual(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsEqual(Macad::Occt::TCollection_AsciiString^ other)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsEqual(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsDifferent(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsDifferent(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsDifferent(Macad::Occt::TCollection_AsciiString^ other)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsDifferent(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsLess(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsLess(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsLess(Macad::Occt::TCollection_AsciiString^ other)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsLess(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsGreater(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsGreater(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsGreater(Macad::Occt::TCollection_AsciiString^ other)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsGreater(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::StartsWith(Macad::Occt::TCollection_AsciiString^ theStartString)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->StartsWith(*(::TCollection_AsciiString*)theStartString->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theStartString);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::EndsWith(Macad::Occt::TCollection_AsciiString^ theEndString)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->EndsWith(*(::TCollection_AsciiString*)theEndString->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(theEndString);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::IntegerValue()
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->IntegerValue();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsIntegerValue()
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsIntegerValue();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsRealValue(bool theToCheckFull)
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsRealValue(theToCheckFull);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsRealValue()
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsRealValue(false);
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsAscii()
{
    bool _result = ((::TCollection_AsciiString*)_NativeInstance)->IsAscii();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_AsciiString::LeftAdjust()
{
    ((::TCollection_AsciiString*)_NativeInstance)->LeftAdjust();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::LeftJustify(int Width, char Filler)
{
    ((::TCollection_AsciiString*)_NativeInstance)->LeftJustify(Width, Filler);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_AsciiString::Length()
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::Location(Macad::Occt::TCollection_AsciiString^ other, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->Location(*(::TCollection_AsciiString*)other->NativeInstance, FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::Location(int N, char C, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->Location(N, C, FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_AsciiString::LowerCase()
{
    ((::TCollection_AsciiString*)_NativeInstance)->LowerCase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Prepend(Macad::Occt::TCollection_AsciiString^ other)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Prepend(*(::TCollection_AsciiString*)other->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_AsciiString::Print(System::IO::TextWriter^ astream)
{
    std::ostringstream oss_astream;
    ((::TCollection_AsciiString*)_NativeInstance)->Print(oss_astream);
    astream->Write(gcnew System::String(oss_astream.str().c_str()));
    System::GC::KeepAlive(this);
}

double Macad::Occt::TCollection_AsciiString::RealValue()
{
    double _result = ((::TCollection_AsciiString*)_NativeInstance)->RealValue();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_AsciiString::RemoveAll(char C, bool CaseSensitive)
{
    ((::TCollection_AsciiString*)_NativeInstance)->RemoveAll(C, CaseSensitive);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::RemoveAll(char what)
{
    ((::TCollection_AsciiString*)_NativeInstance)->RemoveAll(what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Remove(int where, int ahowmany)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Remove(where, ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::Remove(int where)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Remove(where, 1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::RightAdjust()
{
    ((::TCollection_AsciiString*)_NativeInstance)->RightAdjust();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::RightJustify(int Width, char Filler)
{
    ((::TCollection_AsciiString*)_NativeInstance)->RightJustify(Width, Filler);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_AsciiString::Search(System::String^ what)
{
    const char* sz_what = (char*)(void*)Marshal::StringToHGlobalAnsi(what);
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->Search(sz_what);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_what);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::Search(Macad::Occt::TCollection_AsciiString^ what)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->Search(*(::TCollection_AsciiString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::SearchFromEnd(System::String^ what)
{
    const char* sz_what = (char*)(void*)Marshal::StringToHGlobalAnsi(what);
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->SearchFromEnd(sz_what);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_what);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_AsciiString::SearchFromEnd(Macad::Occt::TCollection_AsciiString^ what)
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->SearchFromEnd(*(::TCollection_AsciiString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

void Macad::Occt::TCollection_AsciiString::SetValue(int where, char what)
{
    ((::TCollection_AsciiString*)_NativeInstance)->SetValue(where, what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::SetValue(int where, Macad::Occt::TCollection_AsciiString^ what)
{
    ((::TCollection_AsciiString*)_NativeInstance)->SetValue(where, *(::TCollection_AsciiString*)what->NativeInstance);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Split(int where)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Split(where);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::SubString(int FromIndex, int ToIndex)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->SubString(FromIndex, ToIndex);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

System::String^ Macad::Occt::TCollection_AsciiString::ToCString()
{
    Standard_CString _result = ((::TCollection_AsciiString*)_NativeInstance)->ToCString();
    auto _return = gcnew System::String(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Token(System::String^ separators, int whichone)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    const char* sz_separators = (char*)(void*)Marshal::StringToHGlobalAnsi(separators);
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Token(sz_separators, whichone);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_separators);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Token(System::String^ separators)
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    const char* sz_separators = (char*)(void*)Marshal::StringToHGlobalAnsi(separators);
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Token(sz_separators, 1);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_separators);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_AsciiString::Token()
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = ((::TCollection_AsciiString*)_NativeInstance)->Token(" \t", 1);
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TCollection_AsciiString::Trunc(int ahowmany)
{
    ((::TCollection_AsciiString*)_NativeInstance)->Trunc(ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_AsciiString::UpperCase()
{
    ((::TCollection_AsciiString*)_NativeInstance)->UpperCase();
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_AsciiString::UsefullLength()
{
    int _result = ((::TCollection_AsciiString*)_NativeInstance)->UsefullLength();
    System::GC::KeepAlive(this);
    return _result;
}

char Macad::Occt::TCollection_AsciiString::Value(int where)
{
    char _result = ((::TCollection_AsciiString*)_NativeInstance)->Value(where);
    System::GC::KeepAlive(this);
    return _result;
}

long long unsigned int Macad::Occt::TCollection_AsciiString::HashCode()
{
    long long unsigned int _result = ((::TCollection_AsciiString*)_NativeInstance)->HashCode();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsEqual(Macad::Occt::TCollection_AsciiString^ string1, Macad::Occt::TCollection_AsciiString^ string2)
{
    bool _result = ::TCollection_AsciiString::IsEqual(*(::TCollection_AsciiString*)string1->NativeInstance, *(::TCollection_AsciiString*)string2->NativeInstance);
    System::GC::KeepAlive(string1);
    System::GC::KeepAlive(string2);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsEqual(Macad::Occt::TCollection_AsciiString^ string1, System::String^ string2)
{
    const char* sz_string2 = (char*)(void*)Marshal::StringToHGlobalAnsi(string2);
    bool _result = ::TCollection_AsciiString::IsEqual(*(::TCollection_AsciiString*)string1->NativeInstance, sz_string2);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_string2);
    System::GC::KeepAlive(string1);
    return _result;
}

bool Macad::Occt::TCollection_AsciiString::IsSameString(Macad::Occt::TCollection_AsciiString^ theString1, Macad::Occt::TCollection_AsciiString^ theString2, bool theIsCaseSensitive)
{
    bool _result = ::TCollection_AsciiString::IsSameString(*(::TCollection_AsciiString*)theString1->NativeInstance, *(::TCollection_AsciiString*)theString2->NativeInstance, theIsCaseSensitive);
    System::GC::KeepAlive(theString1);
    System::GC::KeepAlive(theString2);
    return _result;
}



//---------------------------------------------------------------------
//  Class  TCollection_HExtendedString
//---------------------------------------------------------------------

Macad::Occt::TCollection_HExtendedString::TCollection_HExtendedString()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HExtendedString();
}

Macad::Occt::TCollection_HExtendedString::TCollection_HExtendedString(System::String^ message)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    pin_ptr<const wchar_t> pp_message = PtrToStringChars(message);
    NativeInstance = new ::TCollection_HExtendedString((Standard_ExtString)pp_message);
}

Macad::Occt::TCollection_HExtendedString::TCollection_HExtendedString(Macad::Occt::TCollection_ExtendedString^ aString)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HExtendedString(*(::TCollection_ExtendedString*)aString->NativeInstance);
    System::GC::KeepAlive(aString);
}

Macad::Occt::TCollection_HExtendedString::TCollection_HExtendedString(Macad::Occt::TCollection_HAsciiString^ aString)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HExtendedString(Handle(::TCollection_HAsciiString)(aString->NativeInstance));
    System::GC::KeepAlive(aString);
}

void Macad::Occt::TCollection_HExtendedString::AssignCat(Macad::Occt::TCollection_HExtendedString^ other)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->AssignCat(Handle(::TCollection_HExtendedString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

Macad::Occt::TCollection_HExtendedString^ Macad::Occt::TCollection_HExtendedString::Cat(Macad::Occt::TCollection_HExtendedString^ other)
{
    Handle(::TCollection_HExtendedString) _result = ((::TCollection_HExtendedString*)_NativeInstance)->Cat(Handle(::TCollection_HExtendedString)(other->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HExtendedString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _return;
}

void Macad::Occt::TCollection_HExtendedString::Clear()
{
    ((::TCollection_HExtendedString*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

bool Macad::Occt::TCollection_HExtendedString::IsEmpty()
{
    bool _result = ((::TCollection_HExtendedString*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_HExtendedString::Insert(int where, Macad::Occt::TCollection_HExtendedString^ what)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->Insert(where, Handle(::TCollection_HExtendedString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

bool Macad::Occt::TCollection_HExtendedString::IsLess(Macad::Occt::TCollection_HExtendedString^ other)
{
    bool _result = ((::TCollection_HExtendedString*)_NativeInstance)->IsLess(Handle(::TCollection_HExtendedString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_HExtendedString::IsGreater(Macad::Occt::TCollection_HExtendedString^ other)
{
    bool _result = ((::TCollection_HExtendedString*)_NativeInstance)->IsGreater(Handle(::TCollection_HExtendedString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_HExtendedString::IsAscii()
{
    bool _result = ((::TCollection_HExtendedString*)_NativeInstance)->IsAscii();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_HExtendedString::Length()
{
    int _result = ((::TCollection_HExtendedString*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_HExtendedString::Remove(int where, int ahowmany)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->Remove(where, ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HExtendedString::Remove(int where)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->Remove(where, 1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HExtendedString::SetValue(int where, Macad::Occt::TCollection_HExtendedString^ what)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->SetValue(where, Handle(::TCollection_HExtendedString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

Macad::Occt::TCollection_HExtendedString^ Macad::Occt::TCollection_HExtendedString::Split(int where)
{
    Handle(::TCollection_HExtendedString) _result = ((::TCollection_HExtendedString*)_NativeInstance)->Split(where);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HExtendedString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

int Macad::Occt::TCollection_HExtendedString::Search(Macad::Occt::TCollection_HExtendedString^ what)
{
    int _result = ((::TCollection_HExtendedString*)_NativeInstance)->Search(Handle(::TCollection_HExtendedString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

int Macad::Occt::TCollection_HExtendedString::SearchFromEnd(Macad::Occt::TCollection_HExtendedString^ what)
{
    int _result = ((::TCollection_HExtendedString*)_NativeInstance)->SearchFromEnd(Handle(::TCollection_HExtendedString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

System::String^ Macad::Occt::TCollection_HExtendedString::ToExtString()
{
    Standard_ExtString _result = ((::TCollection_HExtendedString*)_NativeInstance)->ToExtString();
    auto _return = gcnew System::String((const wchar_t *)_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HExtendedString^ Macad::Occt::TCollection_HExtendedString::Token(System::String^ separators, int whichone)
{
    pin_ptr<const wchar_t> pp_separators = PtrToStringChars(separators);
    Handle(::TCollection_HExtendedString) _result = ((::TCollection_HExtendedString*)_NativeInstance)->Token((Standard_ExtString)pp_separators, whichone);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HExtendedString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HExtendedString^ Macad::Occt::TCollection_HExtendedString::Token(System::String^ separators)
{
    pin_ptr<const wchar_t> pp_separators = PtrToStringChars(separators);
    Handle(::TCollection_HExtendedString) _result = ((::TCollection_HExtendedString*)_NativeInstance)->Token((Standard_ExtString)pp_separators, 1);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HExtendedString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TCollection_HExtendedString::Trunc(int ahowmany)
{
    ((::TCollection_HExtendedString*)_NativeInstance)->Trunc(ahowmany);
    System::GC::KeepAlive(this);
}

Macad::Occt::TCollection_ExtendedString^ Macad::Occt::TCollection_HExtendedString::String()
{
    ::TCollection_ExtendedString* _result = new ::TCollection_ExtendedString();
    *_result = (::TCollection_ExtendedString)((::TCollection_HExtendedString*)_NativeInstance)->String();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_ExtendedString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TCollection_HExtendedString::Print(System::IO::TextWriter^ astream)
{
    std::ostringstream oss_astream;
    ((::TCollection_HExtendedString*)_NativeInstance)->Print(oss_astream);
    astream->Write(gcnew System::String(oss_astream.str().c_str()));
    System::GC::KeepAlive(this);
}

bool Macad::Occt::TCollection_HExtendedString::IsSameState(Macad::Occt::TCollection_HExtendedString^ other)
{
    bool _result = ((::TCollection_HExtendedString*)_NativeInstance)->IsSameState(Handle(::TCollection_HExtendedString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

Macad::Occt::TCollection_HExtendedString^ Macad::Occt::TCollection_HExtendedString::CreateDowncasted(::TCollection_HExtendedString* instance)
{
    return gcnew Macad::Occt::TCollection_HExtendedString( instance );
}



//---------------------------------------------------------------------
//  Class  TCollection_HAsciiString
//---------------------------------------------------------------------

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString()
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString();
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(System::String^ message)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    const char* sz_message = (char*)(void*)Marshal::StringToHGlobalAnsi(message);
    NativeInstance = new ::TCollection_HAsciiString(sz_message);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_message);
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(int length, char filler)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString(length, filler);
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(int value)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString(value);
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(double value)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString(value);
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(Macad::Occt::TCollection_AsciiString^ aString)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString(*(::TCollection_AsciiString*)aString->NativeInstance);
    System::GC::KeepAlive(aString);
}

Macad::Occt::TCollection_HAsciiString::TCollection_HAsciiString(Macad::Occt::TCollection_HExtendedString^ aString, char replaceNonAscii)
    : Macad::Occt::Standard_Transient(BaseClass::InitMode::Uninitialized)
{
    NativeInstance = new ::TCollection_HAsciiString(Handle(::TCollection_HExtendedString)(aString->NativeInstance), replaceNonAscii);
    System::GC::KeepAlive(aString);
}

void Macad::Occt::TCollection_HAsciiString::AssignCat(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    ((::TCollection_HAsciiString*)_NativeInstance)->AssignCat(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::AssignCat(Macad::Occt::TCollection_HAsciiString^ other)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->AssignCat(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_HAsciiString::Capitalize()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Capitalize();
    System::GC::KeepAlive(this);
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Cat(System::String^ other)
{
    const char* sz_other = (char*)(void*)Marshal::StringToHGlobalAnsi(other);
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Cat(sz_other);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_other);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Cat(Macad::Occt::TCollection_HAsciiString^ other)
{
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Cat(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _return;
}

void Macad::Occt::TCollection_HAsciiString::Center(int Width, char Filler)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Center(Width, Filler);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::ChangeAll(char aChar, char NewChar, bool CaseSensitive)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->ChangeAll(aChar, NewChar, CaseSensitive);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::ChangeAll(char aChar, char NewChar)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->ChangeAll(aChar, NewChar, true);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::Clear()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Clear();
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_HAsciiString::FirstLocationInSet(Macad::Occt::TCollection_HAsciiString^ Set, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->FirstLocationInSet(Handle(::TCollection_HAsciiString)(Set->NativeInstance), FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Set);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::FirstLocationNotInSet(Macad::Occt::TCollection_HAsciiString^ Set, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->FirstLocationNotInSet(Handle(::TCollection_HAsciiString)(Set->NativeInstance), FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(Set);
    return _result;
}

void Macad::Occt::TCollection_HAsciiString::Insert(int where, char what)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Insert(where, what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::Insert(int where, Macad::Occt::TCollection_HAsciiString^ what)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Insert(where, Handle(::TCollection_HAsciiString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

void Macad::Occt::TCollection_HAsciiString::InsertAfter(int Index, Macad::Occt::TCollection_HAsciiString^ other)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->InsertAfter(Index, Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_HAsciiString::InsertBefore(int Index, Macad::Occt::TCollection_HAsciiString^ other)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->InsertBefore(Index, Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

bool Macad::Occt::TCollection_HAsciiString::IsEmpty()
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsEmpty();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsLess(Macad::Occt::TCollection_HAsciiString^ other)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsLess(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsGreater(Macad::Occt::TCollection_HAsciiString^ other)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsGreater(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::IntegerValue()
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->IntegerValue();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsIntegerValue()
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsIntegerValue();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsRealValue()
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsRealValue();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsAscii()
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsAscii();
    System::GC::KeepAlive(this);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsDifferent(Macad::Occt::TCollection_HAsciiString^ S)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsDifferent(Handle(::TCollection_HAsciiString)(S->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsSameString(Macad::Occt::TCollection_HAsciiString^ S)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsSameString(Handle(::TCollection_HAsciiString)(S->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _result;
}

bool Macad::Occt::TCollection_HAsciiString::IsSameString(Macad::Occt::TCollection_HAsciiString^ S, bool CaseSensitive)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsSameString(Handle(::TCollection_HAsciiString)(S->NativeInstance), CaseSensitive);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(S);
    return _result;
}

void Macad::Occt::TCollection_HAsciiString::LeftAdjust()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->LeftAdjust();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::LeftJustify(int Width, char Filler)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->LeftJustify(Width, Filler);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_HAsciiString::Length()
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->Length();
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::Location(Macad::Occt::TCollection_HAsciiString^ other, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->Location(Handle(::TCollection_HAsciiString)(other->NativeInstance), FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::Location(int N, char C, int FromIndex, int ToIndex)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->Location(N, C, FromIndex, ToIndex);
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_HAsciiString::LowerCase()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->LowerCase();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::Prepend(Macad::Occt::TCollection_HAsciiString^ other)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Prepend(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
}

void Macad::Occt::TCollection_HAsciiString::Print(System::IO::TextWriter^ astream)
{
    std::ostringstream oss_astream;
    ((::TCollection_HAsciiString*)_NativeInstance)->Print(oss_astream);
    astream->Write(gcnew System::String(oss_astream.str().c_str()));
    System::GC::KeepAlive(this);
}

double Macad::Occt::TCollection_HAsciiString::RealValue()
{
    double _result = ((::TCollection_HAsciiString*)_NativeInstance)->RealValue();
    System::GC::KeepAlive(this);
    return _result;
}

void Macad::Occt::TCollection_HAsciiString::RemoveAll(char C, bool CaseSensitive)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->RemoveAll(C, CaseSensitive);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::RemoveAll(char what)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->RemoveAll(what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::Remove(int where, int ahowmany)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Remove(where, ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::Remove(int where)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Remove(where, 1);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::RightAdjust()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->RightAdjust();
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::RightJustify(int Width, char Filler)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->RightJustify(Width, Filler);
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_HAsciiString::Search(System::String^ what)
{
    const char* sz_what = (char*)(void*)Marshal::StringToHGlobalAnsi(what);
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->Search(sz_what);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_what);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::Search(Macad::Occt::TCollection_HAsciiString^ what)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->Search(Handle(::TCollection_HAsciiString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::SearchFromEnd(System::String^ what)
{
    const char* sz_what = (char*)(void*)Marshal::StringToHGlobalAnsi(what);
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->SearchFromEnd(sz_what);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_what);
    System::GC::KeepAlive(this);
    return _result;
}

int Macad::Occt::TCollection_HAsciiString::SearchFromEnd(Macad::Occt::TCollection_HAsciiString^ what)
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->SearchFromEnd(Handle(::TCollection_HAsciiString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
    return _result;
}

void Macad::Occt::TCollection_HAsciiString::SetValue(int where, char what)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->SetValue(where, what);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::SetValue(int where, Macad::Occt::TCollection_HAsciiString^ what)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->SetValue(where, Handle(::TCollection_HAsciiString)(what->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(what);
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Split(int where)
{
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Split(where);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::SubString(int FromIndex, int ToIndex)
{
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->SubString(FromIndex, ToIndex);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

System::String^ Macad::Occt::TCollection_HAsciiString::ToCString()
{
    Standard_CString _result = ((::TCollection_HAsciiString*)_NativeInstance)->ToCString();
    auto _return = gcnew System::String(_result);
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Token(System::String^ separators, int whichone)
{
    const char* sz_separators = (char*)(void*)Marshal::StringToHGlobalAnsi(separators);
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Token(sz_separators, whichone);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_separators);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Token(System::String^ separators)
{
    const char* sz_separators = (char*)(void*)Marshal::StringToHGlobalAnsi(separators);
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Token(sz_separators, 1);
    Marshal::FreeHGlobal((System::IntPtr)(void*)sz_separators);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::Token()
{
    Handle(::TCollection_HAsciiString) _result = ((::TCollection_HAsciiString*)_NativeInstance)->Token(" \t", 1);
    auto _return = _result.IsNull() ? nullptr : Macad::Occt::TCollection_HAsciiString::CreateDowncasted(_result.get());
    System::GC::KeepAlive(this);
    return _return;
}

void Macad::Occt::TCollection_HAsciiString::Trunc(int ahowmany)
{
    ((::TCollection_HAsciiString*)_NativeInstance)->Trunc(ahowmany);
    System::GC::KeepAlive(this);
}

void Macad::Occt::TCollection_HAsciiString::UpperCase()
{
    ((::TCollection_HAsciiString*)_NativeInstance)->UpperCase();
    System::GC::KeepAlive(this);
}

int Macad::Occt::TCollection_HAsciiString::UsefullLength()
{
    int _result = ((::TCollection_HAsciiString*)_NativeInstance)->UsefullLength();
    System::GC::KeepAlive(this);
    return _result;
}

char Macad::Occt::TCollection_HAsciiString::Value(int where)
{
    char _result = ((::TCollection_HAsciiString*)_NativeInstance)->Value(where);
    System::GC::KeepAlive(this);
    return _result;
}

Macad::Occt::TCollection_AsciiString^ Macad::Occt::TCollection_HAsciiString::String()
{
    ::TCollection_AsciiString* _result = new ::TCollection_AsciiString();
    *_result = (::TCollection_AsciiString)((::TCollection_HAsciiString*)_NativeInstance)->String();
    auto _return = _result==nullptr ? nullptr : gcnew Macad::Occt::TCollection_AsciiString(_result);
    System::GC::KeepAlive(this);
    return _return;
}

bool Macad::Occt::TCollection_HAsciiString::IsSameState(Macad::Occt::TCollection_HAsciiString^ other)
{
    bool _result = ((::TCollection_HAsciiString*)_NativeInstance)->IsSameState(Handle(::TCollection_HAsciiString)(other->NativeInstance));
    System::GC::KeepAlive(this);
    System::GC::KeepAlive(other);
    return _result;
}

Macad::Occt::TCollection_HAsciiString^ Macad::Occt::TCollection_HAsciiString::CreateDowncasted(::TCollection_HAsciiString* instance)
{
    return gcnew Macad::Occt::TCollection_HAsciiString( instance );
}



//---------------------------------------------------------------------
//  Class  TCollection
//---------------------------------------------------------------------

Macad::Occt::TCollection::TCollection()
    : Macad::Occt::BaseClass<::TCollection>(BaseClass::InitMode::Uninitialized)
{
    _NativeInstance = new ::TCollection();
}

int Macad::Occt::TCollection::NextPrimeForMap(int I)
{
    int _result = ::TCollection::NextPrimeForMap(I);
    return _result;
}


