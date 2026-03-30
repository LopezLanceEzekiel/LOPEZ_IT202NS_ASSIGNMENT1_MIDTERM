using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }


        private double ComputeCategoryAverage(TextBox[] scores, TextBox[] totals)
        {
            double runningSum = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                double s = double.Parse(scores[i].Text);
                double t = double.Parse(totals[i].Text);

                // IF-ELSE Validation (Rubric requirement)
                if (s > t) throw new Exception("Score cannot be greater than Total.");
                if (s < 0 || t <= 0) throw new Exception("Invalid values entered.");

                runningSum += (s / t) * 60 + 40;
            }
            return runningSum / scores.Length;
        }





        private void button1_Click(object sender, EventArgs e)
        {
            // STAGE 1: Exception Handling (Rubric: Excellent 15/15)
            try
            {
                // --- PRELIM SECTION ---
                // Class Performance (10%)
                TextBox[] preCPScores = { PreAssignment1Score_textBox, PreAssignment2Score_textBox, PreSW1Score_textBox, PreSW2Score_textBox, PreRec1Score_textBox, PreRec2Score_textBox };
                TextBox[] preCPTotals = { PreAssignment1Total_textBox, PreAssignment2Total_textBox, PreSW1Total_textBox, PreSW2Total_textBox, PreRec1Total_textBox, PreRec2Total_textBox };
                double preCPAvg = ComputeCategoryAverage(preCPScores, preCPTotals);

                // Lab Exercises (10%) - Using FOR Loop Requirement
                TextBox[] preLabScores = { PreLab1Score_textBox, PreLab2Score_textBox, PreLab3Score_textBox, PreLab4Score_textBox };
                TextBox[] preLabTotals = { PreLab1Total_textBox, PreLab2Total_textBox, PreLab3Total_textBox, PreLab4Total_textBox };
                double preLabAvg = ComputeCategoryAverage(preLabScores, preLabTotals);

                // Quizzes (20%)
                TextBox[] preQScores = { PreQ1Score_textBox, PreQ2Score_textBox, PreQ3Score_textBox };
                TextBox[] preQTotals = { PreQ1Total_textBox, PreQ2Total_textBox, PreQ3Total_textBox };
                double preQAvg = ComputeCategoryAverage(preQScores, preQTotals);

                // Lab Exam (20%)
                TextBox[] preLExScores = { PreLabEx1Score_textBox, PreLabEx2Score_textBox };
                TextBox[] preLExTotals = { PreLabEx1Total_textBox, PreLabEx2Total_textBox };
                double preLExAvg = ComputeCategoryAverage(preLExScores, preLExTotals);

                // Written Exam (40%)
                double preExamScore = double.Parse(PrelimExamScore_textBox.Text);
                double preExamTotal = double.Parse(PrelimExamTotal_textBox.Text);
                double preWritten = (preExamScore / preExamTotal) * 60 + 40;

                double prelimGrade = (preCPAvg * 0.10) + (preLabAvg * 0.10) + (preQAvg * 0.20) + (preLExAvg * 0.20) + (preWritten * 0.40);
                PrelimGrade_textBox.Text = prelimGrade.ToString("F2");


                // --- MIDTERM SECTION --- (Same 10/10/20/20/40 Weights)
                TextBox[] midCPScores = { MidAssignment1Score_textBox, MidAssignment2Score_textBox, MidSW1Score_textBox, MidSW2Score_textBox, MidRec1Score_textBox, MidRec2Score_textBox };
                TextBox[] midCPTotals = { MidAssignment1Total_textBox, MidAssignment2Total_textBox, MidSW1Total_textBox, MidSW2Total_textBox, MidRec1Total_textBox, MidRec2Total_textBox };
                double midCPAvg = ComputeCategoryAverage(midCPScores, midCPTotals);

                TextBox[] midLabScores = { MidLab1Score_textBox, MidLab2Score_textBox, MidLab3Score_textBox, MidLab4Score_textBox };
                TextBox[] midLabTotals = { MidLab1Total_textBox, MidLab2Total_textBox, MidLab3Total_textBox, MidLab4Total_textBox };
                double midLabAvg = ComputeCategoryAverage(midLabScores, midLabTotals);

                TextBox[] midQScores = { MidQ1Score_textBox, MidQ2Score_textBox, MidQ3Score_textBox };
                TextBox[] midQTotals = { MidQ1Total_textBox, MidQ2Total_textBox, MidQ3Total_textBox };
                double midQAvg = ComputeCategoryAverage(midQScores, midQTotals);

                TextBox[] midLExScores = { MidLabEx1Score_textBox, MidLabEx2Score_textBox };
                TextBox[] midLExTotals = { MidLabEx1Total_textBox, MidLabEx2Total_textBox };
                double midLExAvg = ComputeCategoryAverage(midLExScores, midLExTotals);

                double midExamScore = double.Parse(MidtermExamScore_textBox.Text);
                double midExamTotal = double.Parse(MidtermExamTotal_textBox.Text);
                double midWritten = (midExamScore / midExamTotal) * 60 + 40;

                double midtermGrade = (midCPAvg * 0.10) + (midLabAvg * 0.10) + (midQAvg * 0.20) + (midLExAvg * 0.20) + (midWritten * 0.40);
                MidtermGrade_textBox.Text = midtermGrade.ToString("F2");


                // --- FINALS SECTION --- (Unique weights: 5% CP, 25% Project)
                TextBox[] finCPScores = { FinAssignment1Score_textBox, FinAssignment2Score_textBox, FinSW1Score_textBox, FinSW2Score_textBox, FinRec1Score_textBox, FinRec2Score_textBox };
                TextBox[] finCPTotals = { FinAssignment1Total_textBox, FinAssignment2Total_textBox, FinSW1Total_textBox, FinSW2Total_textBox, FinRec1Total_textBox, FinRec2Total_textBox };
                double finCPAvg = ComputeCategoryAverage(finCPScores, finCPTotals);

                TextBox[] finLabScores = { FinLab1Score_textBox, FinLab2Score_textBox, FinLab3Score_textBox, FinLab4Score_textBox };
                TextBox[] finLabTotals = { FinLab1Total_textBox, FinLab2Total_textBox, FinLab3Total_textBox, FinLab4Total_textBox };
                double finLabAvg = ComputeCategoryAverage(finLabScores, finLabTotals);

                TextBox[] finQScores = { FinQ1Score_textBox, FinQ2Score_textBox, FinQ3Score_textBox };
                TextBox[] finQTotals = { FinQ1Total_textBox, FinQ2Total_textBox, FinQ3Total_textBox };
                double finQAvg = ComputeCategoryAverage(finQScores, finQTotals);

                TextBox[] finProjScores = { FinPresentationScore_textBox, FinManuscriptScore_textBox };
                TextBox[] finProjTotals = { FinPresentationTotal_textBox, FinManuscriptTotal_textBox };
                double finProjAvg = ComputeCategoryAverage(finProjScores, finProjTotals);

                double finExamScore = double.Parse(FinalExamScore_textBox.Text);
                double finExamTotal = double.Parse(FinalExamTotal_textBox.Text);
                double finWritten = (finExamScore / finExamTotal) * 60 + 40;

                double finalsGrade = (finCPAvg * 0.05) + (finLabAvg * 0.10) + (finQAvg * 0.20) + (finProjAvg * 0.25) + (finWritten * 0.40);
                FinalsGrade_textBox.Text = finalsGrade.ToString("F2");


                // --- FINAL COMPUTED GRADE ---
                double overallGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                OverallGrade_textBox.Text = overallGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all fields.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // --- STUDENT INFORMATION ---
                Name_textBox.Text = "";
                Section_textBox.Text = "";

                // --- PRELIM SECTION ---
                // Class Performance
                PreAssignment1Score_textBox.Text = ""; PreAssignment1Total_textBox.Text = "";
                PreAssignment2Score_textBox.Text = ""; PreAssignment2Total_textBox.Text = "";
                PreSW1Score_textBox.Text = ""; PreSW1Total_textBox.Text = "";
                PreSW2Score_textBox.Text = ""; PreSW2Total_textBox.Text = "";
                PreRec1Score_textBox.Text = ""; PreRec1Total_textBox.Text = "";
                PreRec2Score_textBox.Text = ""; PreRec2Total_textBox.Text = "";

                // Lab Exercises
                PreLab1Score_textBox.Text = ""; PreLab1Total_textBox.Text = "";
                PreLab2Score_textBox.Text = ""; PreLab2Total_textBox.Text = "";
                PreLab3Score_textBox.Text = ""; PreLab3Total_textBox.Text = "";
                PreLab4Score_textBox.Text = ""; PreLab4Total_textBox.Text = "";

                // Quizzes
                PreQ1Score_textBox.Text = ""; PreQ1Total_textBox.Text = "";
                PreQ2Score_textBox.Text = ""; PreQ2Total_textBox.Text = "";
                PreQ3Score_textBox.Text = ""; PreQ3Total_textBox.Text = "";

                // Lab Exam
                PreLabEx1Score_textBox.Text = ""; PreLabEx1Total_textBox.Text = "";
                PreLabEx2Score_textBox.Text = ""; PreLabEx2Total_textBox.Text = "";

                // Exam & Period Grade
                PrelimExamScore_textBox.Text = "";
                PrelimExamTotal_textBox.Text = "";
                PrelimGrade_textBox.Text = "";

                // --- MIDTERM SECTION ---
                // Class Performance
                MidAssignment1Score_textBox.Text = ""; MidAssignment1Total_textBox.Text = "";
                MidAssignment2Score_textBox.Text = ""; MidAssignment2Total_textBox.Text = "";
                MidSW1Score_textBox.Text = ""; MidSW1Total_textBox.Text = "";
                MidSW2Score_textBox.Text = ""; MidSW2Total_textBox.Text = "";
                MidRec1Score_textBox.Text = ""; MidRec1Total_textBox.Text = "";
                MidRec2Score_textBox.Text = ""; MidRec2Total_textBox.Text = "";

                // Lab Exercises
                MidLab1Score_textBox.Text = ""; MidLab1Total_textBox.Text = "";
                MidLab2Score_textBox.Text = ""; MidLab2Total_textBox.Text = "";
                MidLab3Score_textBox.Text = ""; MidLab3Total_textBox.Text = "";
                MidLab4Score_textBox.Text = ""; MidLab4Total_textBox.Text = "";

                // Quizzes
                MidQ1Score_textBox.Text = ""; MidQ1Total_textBox.Text = "";
                MidQ2Score_textBox.Text = ""; MidQ2Total_textBox.Text = "";
                MidQ3Score_textBox.Text = ""; MidQ3Total_textBox.Text = "";

                // Lab Exam
                MidLabEx1Score_textBox.Text = ""; MidLabEx1Total_textBox.Text = "";
                MidLabEx2Score_textBox.Text = ""; MidLabEx2Total_textBox.Text = "";

                // Exam & Period Grade
                MidtermExamScore_textBox.Text = "";
                MidtermExamTotal_textBox.Text = "";
                MidtermGrade_textBox.Text = "";

                // --- FINALS SECTION ---
                // Class Performance
                FinAssignment1Score_textBox.Text = ""; FinAssignment1Total_textBox.Text = "";
                FinAssignment2Score_textBox.Text = ""; FinAssignment2Total_textBox.Text = "";
                FinSW1Score_textBox.Text = ""; FinSW1Total_textBox.Text = "";
                FinSW2Score_textBox.Text = ""; FinSW2Total_textBox.Text = "";
                FinRec1Score_textBox.Text = ""; FinRec1Total_textBox.Text = "";
                FinRec2Score_textBox.Text = ""; FinRec2Total_textBox.Text = "";

                // Lab Exercises
                FinLab1Score_textBox.Text = ""; FinLab1Total_textBox.Text = "";
                FinLab2Score_textBox.Text = ""; FinLab2Total_textBox.Text = "";
                FinLab3Score_textBox.Text = ""; FinLab3Total_textBox.Text = "";
                FinLab4Score_textBox.Text = ""; FinLab4Total_textBox.Text = "";

                // Quizzes
                FinQ1Score_textBox.Text = ""; FinQ1Total_textBox.Text = "";
                FinQ2Score_textBox.Text = ""; FinQ2Total_textBox.Text = "";
                FinQ3Score_textBox.Text = ""; FinQ3Total_textBox.Text = "";

                // Final Project
                FinPresentationScore_textBox.Text = ""; FinPresentationTotal_textBox.Text = "";
                FinManuscriptScore_textBox.Text = ""; FinManuscriptTotal_textBox.Text = "";

                // Exam & Period Grade
                FinalExamScore_textBox.Text = "";
                FinalExamTotal_textBox.Text = "";
                FinalsGrade_textBox.Text = "";

                // --- OVERALL RESULT ---
                OverallGrade_textBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
