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

}