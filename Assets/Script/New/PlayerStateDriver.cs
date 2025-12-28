using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using ZLinq;
using System.Linq;

namespace HSM
{
    public class PlayerStateDriver : MonoBehaviour
    {
        public PlayerStateContext context = new PlayerStateContext();

        StateMachine stateMachine;
        string lastPath = "";

        #region 地面检测字段
        public Transform groundCheck;//地面检测位置
        public float checkRadius = 0.2f;//检测半径
        public LayerMask groundLayer;//地面检测图层
        #endregion

        #region 刚体控制字段
        public Rigidbody rb;
        #endregion


        private void Awake()
        {
            rb = gameObject.GetOrAddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            context.rb = rb;

            //初始化树和状态机
            Debug.LogError("初始化状态机");

            var root = new PlayerRoot(null, null,context);//构建状态树
            var builder = new StateMachineBuilder(root);
            stateMachine = builder.Build();//构建状态机
        }

        private void Update()
        {
            context.velocity = rb.linearVelocity;

            //目前只控制x轴
            float x = 0f;

            //if(Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) x -= 1f;
            //if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) x += 1f;
            //另一种写法
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;

            context.move.x = Mathf.Clamp(x, -1f, 1f);
            context.isJumpPressed = Input.GetKeyDown(KeyCode.Space);

            context.isGrounded = Physics.CheckSphere(groundCheck.position, checkRadius, groundLayer);

            stateMachine.Update(Time.deltaTime);

            var path = StatePath(stateMachine.rootState.Leaf());
            if (path != lastPath)
            {
                Debug.Log(path);
                lastPath = path;
            }

        }

        private void FixedUpdate()
        {
            //var v = rb.linearVelocity;
            //v.x = context.velocity.x;
            //rb.linearVelocity = v;

            rb.linearVelocity = context.velocity;

            if(Mathf.Abs(rb.linearVelocity.x) < 2f)
                Debug.LogWarning(rb.linearVelocity.x);

            context.velocity = rb.linearVelocity;
        }


        #region 帮助方法
        static string StatePath(State s)
        {
            //return string.Join(" -> ", s.PathToRoot().AsValueEnumerable().Reverse().Select(n => n.GetType().Name));
            return string.Join(" -> ", s.PathToRoot().Reverse().Select(n => n.GetType().Name));
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
            }
        }
        #endregion
    }



    //状态模式中的上下文
    [Serializable]
    public class PlayerStateContext
    {
        public Vector3 move;
        public bool isGrounded;//是否接地
        public bool isJumpPressed;

        public Vector3 velocity;//速度(物理相关)

        //配置参数
        public float moveSpeed = 6f;
        public float accel = 40f;//加速度
        public float jumpSpeed = 7f;

        public Animator anim;
        public Rigidbody rb;
        //其他玩家状态相关的字段
    }
}
