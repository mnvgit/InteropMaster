// MathWrapper.cpp
#include "pch.h"

using namespace System;

namespace CppCliLibrary
{
    public ref class HelloWrapper
    {
    public:

        static String^ SayHello(String^ name)
        {
            return "Hello, " + name + " from C++/CLI!";
        }
    };
}
