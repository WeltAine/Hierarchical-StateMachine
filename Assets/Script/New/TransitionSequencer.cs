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


        public void BeginTransition(State from, State to)
        {
            //退出序列
            currentSequence = new NoopSequence();
            currentSequence.Start();

            nextPhase = () =>
            {
                //切换状态机状态
                stateMachine.ChangeState(from, to);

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
