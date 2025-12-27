using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace HSM
{
    //为层级状态图构建状态机（注入）
    public class StateMachineBuilder
    {
        readonly State rootState;

        public StateMachineBuilder(State rootState) 
        {
            this.rootState = rootState;
        }


        public StateMachine Build()
        {
            StateMachine stateMachine = new StateMachine(rootState);

            Wire(rootState, stateMachine, new HashSet<State>());

            return stateMachine;
        }

        //根据层级结构从目标节点开始深度递归注入状态机（使用反射）
        void Wire(State state, StateMachine stateMachine, HashSet<State> visited)
        {
            if (visited.Contains(state)) return;

            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy;

            FieldInfo machineField = typeof(State).GetField("stateMachine", flags);//从后头的查找子节点哪里我们就能注意到，这里查找的是直接类型（因为子节点结构是在之后的具体状态哪里才引入的）
            machineField.SetValue(state, stateMachine);//注入
            visited.Add(state);

            //FieldInfo[] fields = typeof(State).GetFields(flags);//错误的，这样只能获取到State类型本身的字段，而不是运行时类型的字段
            FieldInfo[] fields = state.GetType().GetFields(flags);//获取运行时类型的字段信息（因为我们是使用实例，它会在运行时确定类型）
            foreach (var field in fields)
            {
                if (!typeof(State).IsAssignableFrom(field.FieldType)) continue;//用cnotinue比嵌套if好多了//确保是State类型
                if (field.Name == "parent") continue;//确保不是叫parent的字段

                State child = (State)field.GetValue(state);
                if (child == null || !ReferenceEquals(state, child.parent)) continue;//确保不是环

                Wire(child, stateMachine, visited);

            }

        }
    }

}
