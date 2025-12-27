using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


namespace HSM
{
    public class StateMachine
    {
        public bool isStarted = false;


        public State rootState;
        TransitionSequencer sequencer;


        public StateMachine(State root)
        {
            rootState = root;
            sequencer = new TransitionSequencer(this);
        }

        public void Start()
        {
            if (isStarted) return;

            rootState?.Enter();
            isStarted = true;
        }

        public void Update(float deltaTime)
        {
            rootState?.Update(deltaTime);
        }

        public void ChangeState(State from, State to)
        {
            State lca = sequencer.Lca(from, to);

            //退出当前状态
            lca.Exit();

            //生成新状态路径栈
            Stack<State> stack = new Stack<State>();
            for (State s = to; to != lca; s = to.parent)
            {
                stack.Push(s);
            }
            stack.Push(lca);

            //进入新状态
            while (stack.Count > 0)
            {
                State s = stack.Pop();
                s.Enter();
            }
            
        }
    }

 }
