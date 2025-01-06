using UnityEngine;
using System.Collections;


#if UNITY_EDITOR
using UnityEditor;
#endif


namespace MagicIconCreator
{

    public class GameMngr : MonoBehaviour
    {

        public static GameMngr me = null;    //use from other script: GameMng.me.SomeVariableOrFunction

        //Awake is always called before any Start functions
        void Awake()
        {
            if (me == null)
            {
                // is first instance ever created in game, save reference and set parent GO to not be destroyed when loading new level
                me = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (me != this)
            {
                // I'm a new instance of GameMngr hanging on a new GO, delete my parent GO and myself at the end of the frame:
                Destroy(gameObject);
            }

            if (me != this) return;


            // do your stuff here
            //...



        }

        // Use this for initialization
        void Start()
        {
            if (me != this) return;


        }

        // Update is called once per frame
        void Update()
        {
            if (me != this) return;

            float scaleSpeed = 0.5f;
            if (InputHandler.GetMouseWheel() < 0) // back
            {
                Vector3 forward = Camera.main.transform.forward;
                Camera.main.transform.position-= forward * scaleSpeed;
            }
            else if (InputHandler.GetMouseWheel() > 0) // back
            {
                Vector3 forward = Camera.main.transform.forward;
                Camera.main.transform.position += forward * scaleSpeed;
            }




            // if playing in Editor, stop playing with ESC:

#if UNITY_EDITOR
            if (InputHandler.EscPressed())
            {
                EditorApplication.ExecuteMenuItem("Edit/Play");
            }
#endif


            // do your stuff here
            //...
        }



    }
}