using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;



///////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    SolverSequence. Tries to 'solve' a problem by calling a sequence of user defined functions (solver).
    Each function tries to solve the problem and returns true if it was successful, otherwise false.

    - In case it solved, the SolverSequence terminates. In any other case the next solver function will
    be called. This continues until all solver have been called.

    There is no update(). The started SolverSequence returns when finished just like any function.
    Usage:

    struct Data
    {
        int x,y;
    }
    Data data= new Data();
    data.x= 10;
    data.y= 20;

    SolverSequence<Data> seq= new  SolverSequence<Data>();
    seq.AddFunction(TryThis);       // TryThis(Data data)
    seq.AddFunction(TryThat);       // TryThat(Data data)

    bool result= seq.StartSequence(data);
    //--- seq is terminated here---//

    Basic idea is to force the coder to divide bigger problems into smaller ones by giving a pattern (each function tries a solve) .
    Much like a state machine.
    Also different 'behaviors' can be modeled  with more ease by chaining solvers in a different order.


*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////


namespace MagicIconCreator
{

    public class SolverSequence<T>
    {

        public delegate bool func(T t);

        List<func> functions = new List<func>();
        func curFunction = null;    // only valid if called during execution of StartSequence()

        //List<func> functions = new List<func>();


        public string dbgInfoString = "";


        public void AddFunction(func f)
        {
            functions.Add(f);
        }


        public bool StartSequence(T t)
        {
            // returns solved

            for (int i = 0; i < functions.Count; i++)
            {
                curFunction = functions[i];


                bool ret = curFunction(t); // execute cur function

                // debug info:
                if (!string.IsNullOrEmpty(dbgInfoString))
                {
                    //DbgLog(ret);
                }

                if (ret) return true;
            }

            return false;
        }





        public static SolverSequence<T> AssembleFromEnumArray<theEnum>(object obj, theEnum[] theEnumArray)
        {
            // assemble all solver used from an array of enum that match the names of functions
            // basically map the enum names into function calls by converting enum->string->function using magical delegate stuff
            // see inventory.cs for usage example

            SolverSequence<T> seq = new SolverSequence<T>();

            for (int i = 0; i < theEnumArray.Length; i++)
            {
                string funcName = theEnumArray[i].ToString();
                SolverSequence<T>.func myfunc;
                myfunc = (SolverSequence<T>.func)Delegate.CreateDelegate(typeof(SolverSequence<T>.func), obj, funcName.ToString());

                seq.AddFunction(myfunc);
            }

            return seq;
        }



        void DbgLog(bool result)
        {
            // for debug info
            string str = dbgInfoString + ": " + curFunction.Method.Name + "(";
            int numParams = curFunction.Method.GetParameters().Length;
            for (int i = 0; i < numParams; i++)
            {
                str += curFunction.Method.GetParameters()[i].ToString();
                if (i < numParams - 1)
                {
                    str += ", ";
                }
            }

            str += ")";
            str += "\n" + result.ToString();

            Debug.Log(str);

        }





    }
}