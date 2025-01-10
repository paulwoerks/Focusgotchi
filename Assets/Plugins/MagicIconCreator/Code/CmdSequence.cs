using UnityEngine;
using System.Collections;
using System.Collections.Generic;

///////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    CmdSequence. Allows for a sequence of functions being executed one after the other.
    use UpdateSequence() in your Update().
    Rules:
        - Only one function (at max) is executed in every call to UpdateSequence(), starting with the first one.
        - If the called function returns false, the sequence steps to the next function, meaning it will call the next function in the next call to UpdateSequence() (next frame).
        - If the called function returns true, the sequence calls it again in the next frame.
        - after the last function returns false, the sequence ends and UpdateSequence() returns false

    UpdateSequence() returns false if the sequence has ended, else true.
    StartSequence() can be called at any time and (re)-starts the sequence
    AddAFrameToWait() adds a cmd that waits a few frames to overcome Unity sync bugs
    AddDelay()  adds a Delay in seconds

    Only functions matching the pattern below are accepted. This is: bool MyFuncName();

*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////


namespace MagicIconCreator
{

    public abstract class CmdSequenceBase
    {
        // base class, only exists to be able to hold a 'current Sequence' variable which can be of different types, see MovementAI
        abstract public bool UpdateSequence();
    }


    public class CmdSequence : CmdSequenceBase
    {

        public delegate bool func();
        List<func> functions = new List<func>();
        int curFuncIndex = 0;
        int callsToBeforeFunc = 0;


        // if(!null) this function will be called directly before calling the next function in the sequence (e.g. allows for initialisation).
        // if it returns false the next function will be skipped
        public delegate bool beforeFunc(func f);
        beforeFunc callBefore = null;

        const int waitFrames = 1;
        int frames = waitFrames;

        List<float> delays = new List<float>();
        int curDelayIndex = 0;
        float curDelayRest = 0;


        //------------------------- add -----------------------------//

        public void AddFunction(func f)
        {
            functions.Add(f);
        }

        public void AddAFrameToWait()
        {
            // to workaround sync bugs in Unity, sometimes actions are delayed one more frame which causes check-functions to trigger wrong
            functions.Add(WaitAFrame);
        }

        public void AddDelay(float sec)
        {
            // wait before executing the next cmd
            functions.Add(Delay);
            delays.Add(sec);
        }


        //------------------------- work -----------------------------//

        public bool StartSequence(beforeFunc f = null)
        {
            // does NOT call the first function. This happens in UpdateSequence()
            callBefore = f;
            curFuncIndex = frames = curDelayIndex = callsToBeforeFunc = 0;

            if (delays.Count > 0)
            {
                curDelayRest = delays[0];
            }

            if (functions.Count == 0) return false;

            return true;
        }


        public override bool UpdateSequence()
        {
            if (curFuncIndex >= functions.Count)
            {
                return false; // sequence finished
            }

            if (callsToBeforeFunc == 0 && callBefore != null && functions[curFuncIndex].Target != this)
            {
                // only call if the function is not a Delay() or AddFrame()
                callsToBeforeFunc++;

                //DbgLogCallBeforeFunc();
                bool callNextFunc = callBefore(functions[curFuncIndex]);
                //DbgLogCallBeforeFuncResult(callNextFunc);


                if (!callNextFunc)
                {
                    curFuncIndex++;
                    callsToBeforeFunc = 0;

                    return true;
                }
            }

            bool ret = functions[curFuncIndex](); // execute cur function
            if (!ret)
            {
                // step to next function
                curFuncIndex++;
                callsToBeforeFunc = 0;
            }

            return true;
        }


        public CmdSequence Sort(IComparer<func> comparer, bool includeCurrentFunction = false)
        {
            // creates a new Seq, adds all functions that have not yet been called to it and sorts it with the comparer.
            // includeCurrentFunction tells if the current active func() should be copied over or not
            // note that all Delay() and AddFrame() functions will not exist in the new comparer.
            // also note that the compare function must know about the objects and their type in the seq.

            int starti = includeCurrentFunction ? curFuncIndex : curFuncIndex + 1;

            CmdSequence newSeq = new CmdSequence();
            for (int i = starti; i < functions.Count; i++)
            {
                func f = functions[i];
                if (f.Target == this) continue; // is a Delay() or AddFrame() function from me, don't copy it to new seq

                newSeq.AddFunction(f);
            }

            if (newSeq.functions.Count > 1)
            {
                newSeq.functions.Sort(comparer);
            }

            return newSeq;

        }




        //------------------------- private -----------------------------//

        bool WaitAFrame()
        {
            frames--;
            if (frames <= 0)
            {
                frames = waitFrames; // reset
                return false;
            }

            return true;

        }


        bool Delay()
        {
            curDelayRest -= Time.deltaTime;
            if (curDelayRest < 0.0f)
            {
                curDelayIndex++;
                if (curDelayIndex < delays.Count)
                {
                    curDelayRest = delays[curDelayIndex];
                }
                return false;
            }

            return true;
        }


        void DbgLogCallBeforeFunc()
        {
            // for debug info
            if (callBefore == null) return;
            string str = "Sequence calls: " + callBefore.Target.ToString() + "->" + callBefore.Method.Name + "(" + functions[curFuncIndex].Target.ToString() + "->" + functions[curFuncIndex].Method.Name + "()" + ")";
            Debug.Log(str);
        }

        void DbgLogCallBeforeFuncResult(bool res)
        {
            // for debug info
            if (callBefore == null) return;
            string str = callBefore.Method.Name + "()";
            str += res ? " returns true" : " returns false";
            Debug.Log(str);
        }





    }







    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /*
        The same thing, but with a parameter that is given to every function
       */
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public class CmdSequence<T> : CmdSequenceBase
    {

        public delegate bool func(T t);
        List<func> functions = new List<func>();
        T param;
        int curFuncIndex = 0;
        int callsToBeforeFunc = 0;


        // if(!null) this function will be called directly before calling the next function in the sequence (e.g. allows for initialisation).
        // if it returns false the next function will be skipped
        public delegate bool beforeFunc(func f, T t);
        beforeFunc callBefore = null;

        const int waitFrames = 1;
        int frames = waitFrames;

        List<float> delays = new List<float>();
        int curDelayIndex = 0;
        float curDelayRest = 0;


        //------------------------- add -----------------------------//

        public void AddFunction(func f)
        {
            functions.Add(f);
        }

        public void AddAFrameToWait()
        {
            // to workaround sync bugs in Unity, sometimes actions are delayed one more frame which causes check-functions to trigger wrong
            functions.Add(WaitAFrame);
        }

        public void AddDelay(float sec)
        {
            // wait before executing the next cmd
            functions.Add(Delay);
            delays.Add(sec);
        }


        //------------------------- work -----------------------------//

        public bool StartSequence(T theParam, beforeFunc f = null)
        {
            // does NOT call the first function. This happens in UpdateSequence()
            callBefore = f;
            param = theParam;

            curFuncIndex = frames = curDelayIndex = callsToBeforeFunc = 0;

            if (delays.Count > 0)
            {
                curDelayRest = delays[0];
            }

            if (functions.Count == 0) return false;

            return true;
        }


        public override bool UpdateSequence()
        {
            if (curFuncIndex >= functions.Count)
            {
                return false; // sequence finished
            }

            if (callsToBeforeFunc == 0 && callBefore != null && functions[curFuncIndex].Target != this)
            {
                // only call if the function is not a Delay() or AddFrame()
                callsToBeforeFunc++;

                //DbgLogCallBeforeFunc();
                bool callNextFunc = callBefore(functions[curFuncIndex], param);
                //DbgLogCallBeforeFuncResult(callNextFunc);


                if (!callNextFunc)
                {
                    curFuncIndex++;
                    callsToBeforeFunc = 0;

                    return true;
                }
            }

            bool ret = functions[curFuncIndex](param); // execute cur function
            if (!ret)
            {
                // step to next function
                curFuncIndex++;
                callsToBeforeFunc = 0;
            }

            return true;
        }


        public CmdSequence<T> Sort(IComparer<func> comparer, bool includeCurrentFunction = false)
        {
            // creates a new Seq, adds all functions that have not yet been called to it and sorts it with the comparer.
            // includeCurrentFunction tells if the current active func() should be copied over or not
            // note that all Delay() and AddFrame() functions will not exist in the new comparer.
            // also note that the compare function must know about the objects and their type in the seq.

            int starti = includeCurrentFunction ? curFuncIndex : curFuncIndex + 1;

            CmdSequence<T> newSeq = new CmdSequence<T>();
            for (int i = starti; i < functions.Count; i++)
            {
                func f = functions[i];
                if (f.Target == this) continue; // is a Delay() or AddFrame() function from me, don't copy it to new seq

                newSeq.AddFunction(f);
            }

            if (newSeq.functions.Count > 1)
            {
                newSeq.functions.Sort(comparer);
            }

            return newSeq;

        }




        //------------------------- private -----------------------------//

        bool WaitAFrame(T t)
        {
            frames--;
            if (frames <= 0)
            {
                frames = waitFrames; // reset
                return false;
            }

            return true;

        }


        bool Delay(T t)
        {
            curDelayRest -= Time.deltaTime;
            if (curDelayRest < 0.0f)
            {
                curDelayIndex++;
                if (curDelayIndex < delays.Count)
                {
                    curDelayRest = delays[curDelayIndex];
                }
                return false;
            }

            return true;
        }


        void DbgLogCallBeforeFunc()
        {
            // for debug info
            if (callBefore == null) return;
            string str = "Sequence calls: " + callBefore.Target.ToString() + "->" + callBefore.Method.Name + "(" + functions[curFuncIndex].Target.ToString() + "->" + functions[curFuncIndex].Method.Name + "()" + ")";
            Debug.Log(str);
        }

        void DbgLogCallBeforeFuncResult(bool res)
        {
            // for debug info
            if (callBefore == null) return;
            string str = callBefore.Method.Name + "()";
            str += res ? " returns true" : " returns false";
            Debug.Log(str);
        }





    }
}