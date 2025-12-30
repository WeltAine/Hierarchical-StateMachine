using System.Collections.Generic;
using System.Linq;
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
            if (!isStarted) Start();

            if (!sequencer.UpdateSqeuence(deltaTime))
                return;

            rootState?.Update(deltaTime);
        }


        public void ChangeState(State from, State to)
        {
            if (from == to || from == null || to == null) return;

            sequencer.RequestTransition(from, to);

        }

        internal void InternalChangeState(State from, State to)
        {

            if (from == to || from == null || to == null) return;

            State lca = sequencer.Lca(from, to);

            //退出当前状态
            lca.Exit();

            //生成新状态路径栈
            Stack<State> stack = new Stack<State>();
            for (State s = to; s != lca; s = s.parent)
            {
                stack.Push(s);
            }
            stack.Push(lca);

            //强制路径进入新状态
            while (stack.Count > 0)
            {
                State s = stack.Pop();
                s.Enter();
                var path = StatePath(rootState.Leaf());
                Debug.LogError(path);
            }

        }


        static string StatePath(State s)
        {
            //return string.Join(" -> ", s.PathToRoot().AsValueEnumerable().Reverse().Select(n => n.GetType().Name));
            return string.Join(" -> ", s.PathToRoot().Reverse().Select(n => n.GetType().Name));
        }

    }

}
