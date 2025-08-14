using LogicLib;
using LogicLib.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PerfectGame
{
    public partial class _Default : Page
    {
        private ContactService contactService = new ContactService();
        protected ContactViewModel contactViewModel = new ContactViewModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                gvList.AutoGenerateColumns = false;
                gvList.DataSource = contactService.GetAllContacts();
                gvList.DataBind();
            }
        }

        protected void GvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var hdn= (HiddenField)gvList.SelectedRow.FindControl("gvHdnId");
            if(int.TryParse(hdn.Value, out var id)) {
                contactViewModel = contactService.GetById(id);
                txtAltPhone.Text = contactViewModel.AlternatePhone;
                txtPhone.Text = contactViewModel.Phone;
                txtEmail.Text = contactViewModel.Email;
                txtFirst.Text = contactViewModel.FirstName;
                txtLast.Text = contactViewModel.LastName;
                hdnId.Value = contactViewModel.Id.ToString();
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            var list = contactService.GetAllContacts();
            var fileName = $"contactsList{DateTime.Now.Ticks}.csv"; // should use current user speicifc identifier
            var path = $"C:\\Scratch\\{fileName}";
            using (var fileWriter = new StreamWriter(path))
            {
                var contactList = list.Select(i => string.Join(",", i.FirstName + " " + i.LastName, i.Email, string.Join(";", i.Phone, i.AlternatePhone))).ToList();
                foreach(var contact in contactList)
                {
                    fileWriter.WriteLine(contact);
                }

                fileWriter.Close();
            }
            Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}");
            Response.TransmitFile(path);
            Response.End();
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            // check valdations, add regex email and phone validator, check for existing by email
            if(!Page.IsValid)
            {
                return;
            }


            var model = new ContactViewModel()
            {
                FirstName = txtFirst.Text,
                LastName = txtLast.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                AlternatePhone = string.IsNullOrEmpty(txtAltPhone.Text) ? null : txtAltPhone.Text,
            };

            if(int.TryParse(hdnId.Value, out var id))
            {
                contactService.Update(id, model);
            }
            else
            {
                contactService.CreateContact(model);
            }

            Response.Redirect(Request.RawUrl);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if(int.TryParse(hdnId.Value, out var id))
            {
                contactService.Delete(id);
                Response.Redirect(Request.RawUrl);
            }
            
        }
    }
}