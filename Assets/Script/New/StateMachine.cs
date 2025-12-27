using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


namespace HSM
{
    public class StateMachine
    {
        public bool isStarted = false;


        State rootState;
        TransitionSequencer sequencer;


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


    public class  TransitionSequencer
    {
        
        //查找公共祖先节点
        public State Lca(State a, State b)
        {
            if (a == null || b == null) return null;


            HashSet<State> set = new();

            for(State tem = a; tem != null; tem = a.parent)
            {
                set.Add(tem);
            }

            for(State tem = b; tem != null; tem = b.parent)
            {
                if (set.Contains(tem))
                {
                    return tem;
                }
            }

            return null;
        }

    }

    public abstract class State {
        StateMachine stateMachine;

        //层级结构相关字段
        public readonly State parent;
        State activeChild;


        protected virtual State GetInitialState() => null;//默认叶子节点（无下一阶段）
        protected virtual State GetTransition() => null;//默认孤立点。（使用时会讲切换条件写入其中）

        //生命周期钩子函数(虚函数，用于实际状态自定义行为)
        protected virtual void OnEnter() { }

        protected virtual void OnUpdate(float deltaTime) { }

        protected virtual void OnExit() { }

        //顺链递归进入
        //进入时设置父节点的活跃子节点，并且查看是否为初次启动
        public void Enter()
        {
            if(parent != null) parent.activeChild = this;
            this.parent.activeChild = this;
            this.OnEnter();

            if(!stateMachine.isStarted)
                this.GetInitialState()?.Enter();
        }

        //逆链递归更新
        public void Update(float deltaTime) 
        {
            activeChild?.Update(deltaTime);
            this.OnUpdate(deltaTime);
        }

        //逆链递归退出
        public void Exit()
        {
            activeChild?.Exit();
            this.OnExit();
            this.parent.activeChild = null;
        }


        //帮助方法

        //输出路径集合（和协程的返回类型不一样，但可能是因为都有MoveNext吧）
        public IEnumerable<State> PathToRoot()
        {
            for(State s = this; s != null; s = s.parent)
            {
                yield return s;
            }
        }

        //输出目前活跃的叶子节点
        public State Leaf()
        {
            State leaf = this;

            while(leaf.activeChild != null)
            {
                leaf = leaf.activeChild;
            }
            return leaf;

        }



    }

}
