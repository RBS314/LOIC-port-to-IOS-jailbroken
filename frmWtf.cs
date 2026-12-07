using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LOIC.Properties;

namespace LOIC;

public class frmWtf : Form
{
	private IContainer components;

	public frmWtf()
	{
		InitializeComponent();
	}

	private void frmWtf_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void frmWtf_KeyDown(object sender, KeyEventArgs e)
	{
		((Form)this).Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		((Control)this).SuspendLayout();
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackgroundImage = (Image)(object)Resources.WTF;
		((Form)this).ClientSize = new Size(416, 300);
		((Form)this).ControlBox = false;
		((Control)this).Name = "frmWtf";
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Click += frmWtf_Click;
		((Control)this).KeyDown += frmWtf_KeyDown;
		((Control)this).ResumeLayout(false);
	}
}
