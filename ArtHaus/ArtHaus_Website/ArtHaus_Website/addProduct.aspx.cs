using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class addProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as Main;
            string type = Convert.ToString(Session["Type"]);
            if (type.ToUpper().Equals("CUSTOMER"))
            {
                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = false;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;
            }
            else if (type.ToUpper().Equals("ARTIST"))
            {
                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = true;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;
            }
            else if (type.ToUpper().Equals("MANAGER"))
            {
                master.getLoginID.Visible = false;
                master.getRegisterID.Visible = false;
                master.getProductsID.Visible = true;
                master.getArtistID.Visible = true;
                master.getArtworkID.Visible = true;
            }
            else
            {
                master.getLoginID.Visible = true;
                master.getRegisterID.Visible = true;
                master.getProductsID.Visible = false;
                master.getArtistID.Visible = false;
                master.getArtworkID.Visible = false;
            }
        }

        //use private variables
        private bool IsOriginal;

        protected void btnIsOriginal_CheckedChanged(object sender, EventArgs e)
        {
            if (btnIsOriginal.Checked == true)
            {
                IsOriginal = true;
                txtQuantity.Value = "1";
            }
            else
            {
                IsOriginal = false;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (Service1Client sc = new Service1Client())
                {
                    string name = txtName.Value;
                    string description = txtDescription.Value;
                    decimal price = Convert.ToDecimal(txtPrice.Value);
                    int quantity = Convert.ToInt32(txtQuantity.Value);
                    string imageUrl = txtImage.Value;
                    string category = txtCategory.Value;
                    string email = txtEmail.Value;

                    // Fix: Handle date properly - only use if IsOriginal is true
                    DateTime? endDate = null;
                    if (IsOriginal && EndDateId.SelectedDate != DateTime.MinValue)
                    {
                        endDate = EndDateId.SelectedDate;
                    }

                    bool added = sc.AddArt(name, description, price, imageUrl, category, email, IsOriginal, quantity, endDate);

                    if (added)
                    {
                        lblResponse.ForeColor = System.Drawing.Color.Green;
                        lblResponse.Text = "Product Added Successfully!";
                    }
                    else
                    {
                        lblResponse.ForeColor = System.Drawing.Color.Red;
                        lblResponse.Text = "Error adding product";
                    }
                }
            }
            catch (Exception ex)
            {
                lblResponse.ForeColor = System.Drawing.Color.Red;
                lblResponse.Text = "Error: " + ex.Message;
            }
        }
    }
}