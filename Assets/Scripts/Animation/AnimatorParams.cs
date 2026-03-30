using UnityEngine;

namespace NpcProject.Animation
{
    /// <summary>
    /// Animator parameter names and hashed IDs for locomotion (2D strafe blend + turn-in-place).
    /// Use hashes when setting parameters in Update for performance.
    /// </summary>
    public static class AnimatorParams
    {
        public const string MoveX = "MoveX";
        public const string MoveY = "MoveY";
        public const string Speed = "Speed";
        public const string Turn90L = "Turn90L";
        public const string Turn90R = "Turn90R";
        public const string Turn180 = "Turn180";
        public const string MeleeAttack = "MeleeAttack";
        public const string RangedAttack = "RangedAttack";
        public const string Hit = "Hit";
        public const string Death = "Death";

        private static int _moveXHash = -1;
        private static int _moveYHash = -1;
        private static int _speedHash = -1;
        private static int _turn90LHash = -1;
        private static int _turn90RHash = -1;
        private static int _turn180Hash = -1;

        public static int MoveXHash => _moveXHash != -1 ? _moveXHash : (_moveXHash = Animator.StringToHash(MoveX));
        public static int MoveYHash => _moveYHash != -1 ? _moveYHash : (_moveYHash = Animator.StringToHash(MoveY));
        public static int SpeedHash => _speedHash != -1 ? _speedHash : (_speedHash = Animator.StringToHash(Speed));
        public static int Turn90LHash => _turn90LHash != -1 ? _turn90LHash : (_turn90LHash = Animator.StringToHash(Turn90L));
        public static int Turn90RHash => _turn90RHash != -1 ? _turn90RHash : (_turn90RHash = Animator.StringToHash(Turn90R));
        public static int Turn180Hash => _turn180Hash != -1 ? _turn180Hash : (_turn180Hash = Animator.StringToHash(Turn180));
        private static int _meleeAttackHash = -1;
        public static int MeleeAttackHash => _meleeAttackHash != -1 ? _meleeAttackHash : (_meleeAttackHash = Animator.StringToHash(MeleeAttack));
        private static int _rangedAttackHash = -1;
        public static int RangedAttackHash => _rangedAttackHash != -1 ? _rangedAttackHash : (_rangedAttackHash = Animator.StringToHash(RangedAttack));
        private static int _hitHash = -1;
        public static int HitHash => _hitHash != -1 ? _hitHash : (_hitHash = Animator.StringToHash(Hit));
        private static int _deathHash = -1;
        public static int DeathHash => _deathHash != -1 ? _deathHash : (_deathHash = Animator.StringToHash(Death));
    }
}
