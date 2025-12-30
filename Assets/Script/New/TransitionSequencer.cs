using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;


namespace HSM
{
    public class  TransitionSequencer
    {
        private readonly StateMachine stateMachine;


        ISequence currentSequence;
        Action nextPhase;

        (State from, State to)? pending; //待处理切换，只有这一个备用停车位，每当有新的待执行切换时都需要更新它，遗弃以前的

        public TransitionSequencer(StateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
        }

        public void RequestTransition(State from, State to)
        {
            if (from == null || to == null || from == to) return;

            if(currentSequence != null)
            {
                pending = (from, to);//在有序列被执行时，新的待切换请求会覆旧的待切换的请求（保证玩家是在玩游戏而不是想导演一样指挥演员的一系列动作）
            }
            else
            {
                BeginTransition(from, to);
            }
        }

        public void BeginTransition(State from, State to)
        {
            //退出序列
            currentSequence = new NoopSequence();
            currentSequence.Start();

            nextPhase = () =>
            {
                //切换状态机状态
                stateMachine.InternalChangeState(from, to);

                //进入序列
                currentSequence = new NoopSequence();
                currentSequence.Start();
            };
        }

        public bool UpdateSqeuence(float deltaTime)
        {
            //序列为空执行完毕

            if(currentSequence != null)
            {
                if (currentSequence.Update())
                {
                    if(nextPhase != null)
                    {
                        var next = nextPhase;
                        nextPhase = null;
                        next();

                    }else{
                        EndTransition();
                    }

                    return currentSequence == null;
                }
            }

            return true;

        }

        public void EndTransition()
        {
            currentSequence = null;

            if(pending.HasValue)
            {
                var temPending = pending.Value;
                pending = null;
                BeginTransition(temPending.from, temPending.to);
            }
        }


        //查找公共祖先节点
        public State Lca(State a, State b)
        {
            if (a == null || b == null || a == b) return null;


            HashSet<State> set = new();

            for(State tem = a; tem != null; tem = tem.parent)
            {
                set.Add(tem);
            }

            for(State tem = b; tem != null; tem = tem.parent)
            {
                if (set.Contains(tem))
                {
                    return tem;
                }
            }

            return null;
        }

    }

}
