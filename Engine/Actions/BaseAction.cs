using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Actions
{
    public abstract class BaseAction
    {
        protected readonly GameItem _item;

        public event EventHandler<string> OnActionPerformed;

        protected BaseAction(GameItem item) 
        {
            _item = item;
        }

        protected void ReportResult(string result) 
        {
            OnActionPerformed?.Invoke(this, result);
        }
    }
}
