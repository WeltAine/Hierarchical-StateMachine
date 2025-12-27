using UnityEditor;
using UnityEngine;


namespace HSM
{
    public class StateMachine
    {
        State rootState;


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
        public void Enter()
        {
            this.OnEnter();
            activeChild?.Enter();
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
        }
    }

}
