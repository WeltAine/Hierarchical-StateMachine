using System.Collections.Generic;


namespace HSM
{
    public class  TransitionSequencer
    {
        private readonly StateMachine stateMachine;

        public TransitionSequencer(StateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
        }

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

}
