using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;


//这是一个异步活动接口
//状态机的Enter，Update，Exit中放置的是同步过程
//这里可以通过序列来进行异步活动

//其实我还是不太明白把异步分开的确切好处，管理上确实更好
//但不这么做，直接写进状态的生命周期方法里会是什么样子我没有见过，不知道会出现什么样的困难

namespace HSM
{
    public enum ActivityMode
    {
        Inactive,       //死
        Activiting,     //复活中
        Active,         //活
        Deactiviting    //走马灯中

    }

    public interface IActivity
    {
        ActivityMode Mode { get; }

        Task ActivateAsync(CancellationToken ct);//复活异步过程

        Task DeactivateAsync(CancellationToken ct);//走马灯异步过程
    }

    public abstract class Activity : IActivity
    {
        public ActivityMode Mode { get; private set; }

        //public Func<CancellationToken, Task> AsyncTask;

        //模板方法
        public async Task ActivateAsync(CancellationToken ct)
        {
            if (Mode != ActivityMode.Inactive) return;

            Mode = ActivityMode.Activiting;
            //await AsyncTask?.Invoke(ct);
            await InternalActivateAsync(ct);
            Mode = ActivityMode.Active;
        }

        //步骤
        public virtual async Task InternalActivateAsync(CancellationToken ct)
        {
            await Task.CompletedTask;
        }

        //模板方法
        public async Task DeactivateAsync(CancellationToken ct)
        {
            if (Mode == ActivityMode.Active) return;

            Mode = ActivityMode.Deactiviting;
            await InternalDeactivateAsync(ct);
            Mode = ActivityMode.Inactive;

        }

        public virtual async Task InternalDeactivateAsync(CancellationToken ct)
        {
            await Task.CompletedTask;
        }
    }

    public delegate Task PhaseStep(CancellationToken ct);//自定义函数指针类型
}

