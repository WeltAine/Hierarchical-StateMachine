using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;


namespace HSM
{
    public class  TransitionSequencer
    {
        private readonly StateMachine stateMachine;


        ISequence currentSequence;
        CancellationTokenSource cts = new CancellationTokenSource();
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
            //currentSequence = new NoopSequence();
            //currentSequence.Start();

            State lca = Lca(from, to);
            List<State> exitChain = StatesToExit(from, lca);
            List<State> enterChain = StatesToEnter(lca, to);
            currentSequence = new SequentialSequence(GatherPhaseSteps(exitChain, true), cts.Token);
            //currentSequence = new ParallelSequence(GatherPhaseSteps(exitChain, true), cts.Token);

            currentSequence.Start();

            nextPhase = () =>
            {
                //切换状态机状态
                stateMachine.InternalChangeState(from, to);

                //进入序列
                //currentSequence = new NoopSequence();
                //currentSequence.Start();

                currentSequence = new SequentialSequence(GatherPhaseSteps(enterChain, false), cts.Token);
                //currentSequence = new ParallelSequence(GatherPhaseSteps(enterChain, false), cts.Token);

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

        //
        public List<State> StatesToExit(State from, State lca)
        {
            List<State> states = new List<State>();

            for(State s = from; s != lca; s = s.parent)
            {
                states.Add(s);
            }

            return states;
        }

        public List<State> StatesToEnter(State lca, State to)
        {
            Stack<State> stack = new Stack<State>();

            for(State s = to; s != lca; s = s.parent)
            {
                stack.Push(s);
            }

            return new List<State>(stack);
        }

        public List<PhaseStep> GatherPhaseSteps(List<State> states, bool deactivate)
        {
            List<PhaseStep> steps = new List<PhaseStep>();

            foreach (State state in states)
            {
                if (state.Activites == null) continue;
                foreach(var activity in state.Activites)
                {
                    switch (deactivate)
                    {
                        case true:
                            if (activity.Mode == ActivityMode.Active)
                            {
                                steps.Add(ct => activity.DeactivateAsync(ct));
                            }
                            break;
                        case false:
                            if (activity.Mode == ActivityMode.Inactive)
                            {
                                steps.Add(ct => activity.ActivateAsync(ct));
                            }
                            break;
                    }
                }
            }

            return steps;
        }
    }

}
