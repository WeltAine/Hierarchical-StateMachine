using NUnit.Framework;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

namespace HSM
{
    //状态的切换是会一次完成，但是状态不会开始更新
    //等到切换过程中的执行序列执行完毕后才会开始状态的更新

    //序列只是活动的执行方式的编排，状态掌握的是活动，而非序列

    interface ISequence
    {
        bool IsDone { get; }//序列是否完成
        void Start();//开始序列
        bool Update();//序列执行
    }



    //空序列，不会执行任何活动
    public class NoopSequence : ISequence
    {
        public bool IsDone { get; private set; }

        public void Start()
        {
            IsDone = true;
        }

        public bool Update()
        {
            return IsDone;
        }
    }


    public class SequentialSequence : ISequence
    {
        List<PhaseStep> steps;
        int index = -1;
        Task currentTask;
        CancellationToken token;


        public SequentialSequence(List<PhaseStep> steps, CancellationToken token)
        {
            this.steps = steps;
            this.token = token;
        }

        public bool IsDone { get; private set; }

        public void Start()
        {
            if (steps?.Count == 0 || steps == null)
            {
                IsDone = true;
                return;
            }

            IsDone = false;
            Next();
        }

        public bool Update()
        {
            if (IsDone) return IsDone;//currentTask可能为null

            if (currentTask.IsCompleted || currentTask == null) 
                IsDone = !Next();
            return IsDone;
        }

        private bool Next()
        {
            index++;

            if(index < steps.Count)
            {
                currentTask = steps[index](token);
                return true;
            }
            else
            {
                index = -1;
                currentTask = null;

                return false;
            }
        }
    }

    public class ParallelSequence : ISequence
    {
        List<PhaseStep> steps;
        List<Task> currentTasks;
        CancellationToken token;

        public ParallelSequence(List<PhaseStep> steps, CancellationToken token)
        {
            this.steps = steps;
            this.token = token;
        }

        public bool IsDone { get; private set; }

        public void Start()
        {
            if (steps?.Count == 0 || steps == null)
            {
                IsDone = true;
                return;
            }

            IsDone = false;
            currentTasks = new List<Task>();

            foreach (var step in steps)
            {
                currentTasks.Add(step(token));
            }
        }

        public bool Update()
        {
            if (IsDone) return IsDone;//currentTasks可能为null


            if (currentTasks.TrueForAll(task => task.IsCompleted) || currentTasks == null)
            {
                IsDone = true;
            }

            return IsDone;
        }
    }

}