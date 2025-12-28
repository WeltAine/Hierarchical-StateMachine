using HSM;
using UnityEngine;


namespace HSM
{

    #region 顶层 Root
    public class PlayerRoot : State
    {
        PlayerStateContext context;

        public GroundedState groundedState;
        public AirborneState airborneState;

        //hhh，小诡异，既然参数可以传stateMachine，我们还要StateMachineBuilder干嘛？？多一条构建路线么
        public PlayerRoot(StateMachine stateMachine, State parent, PlayerStateContext context) : base(stateMachine, parent)
        {
            this.context = context;

            groundedState = new GroundedState(stateMachine, this, context);
            airborneState = new AirborneState(stateMachine, this, context);
        }

        //下层下推规则
        protected override State GetInitialState() => context.isGrounded ? groundedState : airborneState;//根据接地状态决定下推状态（进入状态）

        //同层切换规则
        protected override State GetTransition() => null;//同层无可切换点

    }
    #endregion


    #region 第二层 Root => { Grounded, Airborne } 
    public class GroundedState : State
    {
        PlayerStateContext context;

        public IdelState idelState;
        public MoveState moveState;

        public GroundedState(StateMachine stateMachine, State parent, PlayerStateContext context) : base(stateMachine, parent)
        {
            this.context = context;

            idelState = new IdelState(stateMachine, this, context);
            moveState = new MoveState(stateMachine, this, context);
        }

        protected override State GetInitialState() => context.move.magnitude > 0.05f ? moveState : idelState;

        protected override State GetTransition()
        {
            if (context.isJumpPressed)
            {
                context.velocity += Vector3.up * context.jumpSpeed;

                return ((PlayerRoot)parent).airborneState;
            }

            return context.isGrounded ? null : ((PlayerRoot)parent).airborneState;

        }
    }


    public class AirborneState : State
    {
        PlayerStateContext context;
        public AirborneState(StateMachine stateMachine, State parent, PlayerStateContext context) : base(stateMachine, parent)
        {
            this.context = context;
        }

        protected override State GetInitialState() => null;

        protected override State GetTransition() => context.isGrounded ? ((PlayerRoot)parent).groundedState : null;

    }
    #endregion


    #region 第三层 Root => Grounded => { Idle, Move }

    //这两个类只与水平操作和速度相关
    public class  MoveState : State
    {
        PlayerStateContext context;

        public MoveState(StateMachine stateMachine, State parent, PlayerStateContext context) : base(stateMachine, parent)
        {
            this.context = context;
        }

        protected override State GetInitialState() => null;

        protected override State GetTransition() => new Vector2(context.move.x, context.move.z).magnitude <= 0.05f ? ((GroundedState)parent).idelState : null;


        protected override void OnUpdate(float deltaTime)
        {
            Vector3 targetHorizontalSpeed = context.move * context.moveSpeed;

            Vector3 currentHorizontalSpeed = new Vector3(context.rb.linearVelocity.x, 0f, context.rb.linearVelocity.z);
            float t = deltaTime / ((targetHorizontalSpeed - currentHorizontalSpeed).magnitude / context.accel);
            t = Mathf.Clamp(t, 0f, 1f);

            context.velocity = Vector3.LerpUnclamped(currentHorizontalSpeed, targetHorizontalSpeed, t) + context.velocity.y * Vector3.up;
        }
    }

    public class IdelState : State
    {
        PlayerStateContext context;

        public IdelState(StateMachine stateMachine, State parent, PlayerStateContext context) : base(stateMachine, parent)
        {
            this.context = context;
        }

        protected override State GetInitialState() => null;

        protected override State GetTransition() => context.move.magnitude > 0.05f ? ((GroundedState)parent).moveState : null;

        protected override void OnEnter()
        {
            context.velocity = context.velocity.y * Vector3.up;
        }
    }


    #endregion
}
