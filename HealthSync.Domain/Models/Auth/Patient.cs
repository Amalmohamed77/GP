using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Basic;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.HealthSync.core.Models.Auth
{
    public class Patient
    {
        public int? Family_ID { get; set; }
        public string Patient_ID { get; set; }
        public virtual User UserInformation {get;set;}
        public string Category { get; set; } //! DM or SYM or NOT
        // public int? Family_Id { get; set; }
        public virtual Family? Family {get; set;}
        public virtual IEnumerable<Doctor> Doctors { get; set; }
        public virtual IEnumerable<DoctorPatient> PatientDoctors { get; set; }
        public virtual IEnumerable<DoctorClinic> DoctorClinics { get; set; }
        public virtual IEnumerable<Appointment> Appointments { get; set; }
        public virtual IEnumerable<VitalSign> VitalSigns { get; set; }
    }
}

//? DM (Diabetes Mellitus):
//? Refers to patients who have been diagnosed with Diabetes Mellitus, a group of diseases characterized 
//? by high blood sugar levels. Patients categorized under DM may require special management due to their condition, 
//? especially concerning diet, medications, and monitoring blood glucose levels.

//? NOT (Not Applicable or No Symptoms):
//? This can mean that the patient does not have a specific condition being monitored (such as diabetes) or simply
//? that a certain categorization (like DM or SYM) does not apply to them. Alternatively, it could indicate that the patient 
//? is not exhibiting symptoms relevant to the categorization process.

//? SYM (Symptomatic):
//? Refers to patients who are showing symptoms of a disease or condition. In this category, patients are actively displaying
//? signs or symptoms that require medical attention, monitoring, or diagnosis, and are therefore categorized based on their symptomatic presentation.