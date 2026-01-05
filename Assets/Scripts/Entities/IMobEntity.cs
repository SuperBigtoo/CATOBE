using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Scripts.Entities
{
    public interface IMobEntity
    {
        public CapsuleCollider2D GetHitBoxCollider();
    }
}
