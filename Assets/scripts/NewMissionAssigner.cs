using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewMissionAssigner : StateMachineBehaviour
{
   

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    //override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        CallAssignNewMission();
    }

    private void CallAssignNewMission()
    {
       Debug.Log("exiting state of mission fading"); 
       GameObject gameObjectMissionHandler = GameObject.FindGameObjectWithTag("MissionProgressBar");
       Debug.Log("mission progress bar:" + gameObjectMissionHandler);
       if(gameObjectMissionHandler != null)
       {
            MissionProgressBar missionHandler = gameObjectMissionHandler.GetComponent<MissionProgressBar>();
            missionHandler.AssignNewRandomMission();
       }
    }
    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
