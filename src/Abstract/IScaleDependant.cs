using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

namespace Mallet.src.Abstract
{
	public interface IScaleDependant
	{
		public StaticBody3D ColliderBody { get; set; }
	}
}
