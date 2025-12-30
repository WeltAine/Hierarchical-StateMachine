using System.Collections.Generic;


namespace HSM
{
    public abstract class State {
        StateMachine stateMachine;

        
        #region 层级结构相关字段
        public readonly State parent;
        State activeChild;
        #endregion

        #region 异步活动
        List<Activity> activities;
        public IReadOnlyList<Activity> Activites => activities;
        #endregion


        public State(StateMachine stateMachine, State parent = null)
        {
            this.stateMachine = stateMachine;
            this.parent = parent;
        }

        #region 状态判定方法
        //我突然注意到，我们可以把状态的迁移判定完全记录的状态类中，也就是两个Get方法内部都有对上下文的访问，来决定下一状态，这样完全让客户端（使用方）没有参与的余地
        protected virtual State GetInitialState() => null;//默认叶子节点（无下一阶段）(这里也加入条件判定)
        protected virtual State GetTransition() => null;//默认孤立点。（使用时会讲切换条件写入其中）
        #endregion


        #region 生命周期方法
        //生命周期钩子函数(虚函数，用于实际状态自定义行为)
        protected virtual void OnEnter() { }

        protected virtual void OnUpdate(float deltaTime) { }

        protected virtual void OnExit() { }

        //顺链递归进入
        //进入时设置父节点的活跃子节点，并且查看是否为初次启动
        public void Enter()
        {
            if(parent != null) parent.activeChild = this;
            this.OnEnter();

            this.GetInitialState()?.Enter();
        }

        //逆链递归更新
        public void Update(float deltaTime) 
        {
            State aim = this.GetTransition();//当前状态是否有想要转换的目标状态
            if (aim != null)
            {
                stateMachine.ChangeState(this, aim);
                return;
            }

            //没有要迁移的那就保持不变，继续更新
            activeChild?.Update(deltaTime);
            this.OnUpdate(deltaTime);
        }

        //逆链递归退出
        public void Exit()
        {
            activeChild?.Exit();
            this.OnExit();
            if(this.parent != null) parent.activeChild = null;
        }
        #endregion

        
        #region 帮助方法
        //输出路径集合（和协程的返回类型不一样，但可能是因为都有MoveNext吧）
        public IEnumerable<State> PathToRoot()
        {
            for (State s = this; s != null; s = s.parent)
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
        #endregion


    }

}
