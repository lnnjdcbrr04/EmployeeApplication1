namespace EmployeeApplication
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblJobTitle = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtJob = new System.Windows.Forms.TextBox();
            this.txtDept = new System.Windows.Forms.TextBox();
            this.txtHourRate = new System.Windows.Forms.TextBox();
            this.txtWorkedhours = new System.Windows.Forms.TextBox();
            this.lblWorkedHours = new System.Windows.Forms.Label();
            this.lblHourRate = new System.Windows.Forms.Label();
            this.btnComputeSalary = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblFname = new System.Windows.Forms.Label();
            this.lblBasicSalary = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lbllastresult = new System.Windows.Forms.Label();
            this.lblsalaryresult = new System.Windows.Forms.Label();
            this.lblnameresult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(27, 67);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(74, 17);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First Name";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(27, 122);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(78, 17);
            this.lblDepartment.TabIndex = 1;
            this.lblDepartment.Text = "Department";
            // 
            // lblJobTitle
            // 
            this.lblJobTitle.AutoSize = true;
            this.lblJobTitle.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJobTitle.Location = new System.Drawing.Point(210, 122);
            this.lblJobTitle.Name = "lblJobTitle";
            this.lblJobTitle.Size = new System.Drawing.Size(57, 17);
            this.lblJobTitle.TabIndex = 2;
            this.lblJobTitle.Text = "Job Title";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(210, 68);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(74, 17);
            this.lblLastName.TabIndex = 3;
            this.lblLastName.Text = "Last Name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.Location = new System.Drawing.Point(30, 88);
            this.txtFirstName.Multiline = true;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(162, 25);
            this.txtFirstName.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.Location = new System.Drawing.Point(211, 88);
            this.txtLastName.Multiline = true;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(162, 25);
            this.txtLastName.TabIndex = 5;
            // 
            // txtJob
            // 
            this.txtJob.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJob.Location = new System.Drawing.Point(211, 143);
            this.txtJob.Multiline = true;
            this.txtJob.Name = "txtJob";
            this.txtJob.Size = new System.Drawing.Size(162, 25);
            this.txtJob.TabIndex = 6;
            // 
            // txtDept
            // 
            this.txtDept.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDept.Location = new System.Drawing.Point(30, 143);
            this.txtDept.Multiline = true;
            this.txtDept.Name = "txtDept";
            this.txtDept.Size = new System.Drawing.Size(162, 25);
            this.txtDept.TabIndex = 7;
            // 
            // txtHourRate
            // 
            this.txtHourRate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHourRate.Location = new System.Drawing.Point(30, 219);
            this.txtHourRate.Multiline = true;
            this.txtHourRate.Name = "txtHourRate";
            this.txtHourRate.Size = new System.Drawing.Size(162, 25);
            this.txtHourRate.TabIndex = 11;
            // 
            // txtWorkedhours
            // 
            this.txtWorkedhours.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWorkedhours.Location = new System.Drawing.Point(211, 219);
            this.txtWorkedhours.Multiline = true;
            this.txtWorkedhours.Name = "txtWorkedhours";
            this.txtWorkedhours.Size = new System.Drawing.Size(162, 25);
            this.txtWorkedhours.TabIndex = 10;
            // 
            // lblWorkedHours
            // 
            this.lblWorkedHours.AutoSize = true;
            this.lblWorkedHours.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkedHours.Location = new System.Drawing.Point(210, 198);
            this.lblWorkedHours.Name = "lblWorkedHours";
            this.lblWorkedHours.Size = new System.Drawing.Size(121, 17);
            this.lblWorkedHours.TabIndex = 9;
            this.lblWorkedHours.Text = "Total hours worked";
            // 
            // lblHourRate
            // 
            this.lblHourRate.AutoSize = true;
            this.lblHourRate.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHourRate.Location = new System.Drawing.Point(27, 198);
            this.lblHourRate.Name = "lblHourRate";
            this.lblHourRate.Size = new System.Drawing.Size(89, 17);
            this.lblHourRate.TabIndex = 8;
            this.lblHourRate.Text = "Rate per hour";
            // 
            // btnComputeSalary
            // 
            this.btnComputeSalary.BackColor = System.Drawing.Color.RosyBrown;
            this.btnComputeSalary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComputeSalary.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComputeSalary.Location = new System.Drawing.Point(150, 267);
            this.btnComputeSalary.Name = "btnComputeSalary";
            this.btnComputeSalary.Size = new System.Drawing.Size(106, 30);
            this.btnComputeSalary.TabIndex = 12;
            this.btnComputeSalary.Text = "Compute Salary";
            this.btnComputeSalary.UseVisualStyleBackColor = false;
            this.btnComputeSalary.Click += new System.EventHandler(this.btnComputeSalary_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Britannic Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(147, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 15);
            this.label7.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Britannic Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(110, 27);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(182, 23);
            this.label8.TabIndex = 14;
            this.label8.Text = "EMPLOYEE SALARY";
            // 
            // lblFname
            // 
            this.lblFname.AutoSize = true;
            this.lblFname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFname.Location = new System.Drawing.Point(35, 324);
            this.lblFname.Name = "lblFname";
            this.lblFname.Size = new System.Drawing.Size(80, 19);
            this.lblFname.TabIndex = 15;
            this.lblFname.Text = "First Name:";
            // 
            // lblBasicSalary
            // 
            this.lblBasicSalary.AutoSize = true;
            this.lblBasicSalary.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasicSalary.Location = new System.Drawing.Point(35, 366);
            this.lblBasicSalary.Name = "lblBasicSalary";
            this.lblBasicSalary.Size = new System.Drawing.Size(87, 19);
            this.lblBasicSalary.TabIndex = 16;
            this.lblBasicSalary.Text = "Basic Salary:";
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.Location = new System.Drawing.Point(35, 345);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(79, 19);
            this.lblLname.TabIndex = 17;
            this.lblLname.Text = "Last Name:";
            // 
            // lbllastresult
            // 
            this.lbllastresult.AutoSize = true;
            this.lbllastresult.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllastresult.Location = new System.Drawing.Point(134, 345);
            this.lbllastresult.Name = "lbllastresult";
            this.lbllastresult.Size = new System.Drawing.Size(95, 19);
            this.lbllastresult.TabIndex = 20;
            this.lbllastresult.Text = "last name here";
            // 
            // lblsalaryresult
            // 
            this.lblsalaryresult.AutoSize = true;
            this.lblsalaryresult.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsalaryresult.Location = new System.Drawing.Point(134, 366);
            this.lblsalaryresult.Name = "lblsalaryresult";
            this.lblsalaryresult.Size = new System.Drawing.Size(45, 19);
            this.lblsalaryresult.TabIndex = 19;
            this.lblsalaryresult.Text = "00.00";
            // 
            // lblnameresult
            // 
            this.lblnameresult.AutoSize = true;
            this.lblnameresult.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnameresult.Location = new System.Drawing.Point(134, 324);
            this.lblnameresult.Name = "lblnameresult";
            this.lblnameresult.Size = new System.Drawing.Size(97, 19);
            this.lblnameresult.TabIndex = 18;
            this.lblnameresult.Text = "first name here";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(404, 403);
            this.Controls.Add(this.lbllastresult);
            this.Controls.Add(this.lblsalaryresult);
            this.Controls.Add(this.lblnameresult);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.lblBasicSalary);
            this.Controls.Add(this.lblFname);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnComputeSalary);
            this.Controls.Add(this.txtHourRate);
            this.Controls.Add(this.txtWorkedhours);
            this.Controls.Add(this.lblWorkedHours);
            this.Controls.Add(this.lblHourRate);
            this.Controls.Add(this.txtDept);
            this.Controls.Add(this.txtJob);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblJobTitle);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.lblFirstName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtJob;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.TextBox txtHourRate;
        private System.Windows.Forms.TextBox txtWorkedhours;
        private System.Windows.Forms.Label lblWorkedHours;
        private System.Windows.Forms.Label lblHourRate;
        private System.Windows.Forms.Button btnComputeSalary;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.Label lblBasicSalary;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lbllastresult;
        private System.Windows.Forms.Label lblsalaryresult;
        private System.Windows.Forms.Label lblnameresult;
    }
}

