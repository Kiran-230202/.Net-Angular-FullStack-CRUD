import { Component, OnInit } from '@angular/core';
import { CitizenListModel, CitizenModel } from '../model/citizen.model';
import { FormsModule } from '@angular/forms';
import { CitizenService } from '../services/citizen.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-citizen-form',
  imports: [CommonModule, FormsModule],
  templateUrl: './citizen-form.component.html',
  styleUrl: './citizen-form.component.scss'
})
export class CitizenFormComponent implements OnInit {
  public citizenModel: CitizenModel = new CitizenModel();
  public isEdit: boolean = false;
  public isView: boolean = false;
  public citizenListModel: CitizenListModel = new CitizenListModel();
  constructor(private citizenService: CitizenService, private route: ActivatedRoute, private router: Router) {
  }

  ngOnInit() {
    this.getForList();
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.isEdit = true;
        this.getById(+params['id']);
      }
    })
    this.route.data.subscribe(data => {
      this.isView = data['isView'] === true;
    });
  }

  public getForList() {
    this.citizenService.getForList().subscribe(data => {
      this.citizenListModel = data;
    })
  }
  public getById(id: number) {
    this.citizenService.getById(id).subscribe(data => {
    if (data.dob) {
      const dobStr = data.dob.split('T')[0]; 
      data.dob = dobStr;
    }
      this.citizenModel = data;
    })
  }
  onCountryChange(countryId: number) {
    this.citizenListModel.states = this.citizenListModel.states?.filter((state) => state.countryId == countryId);
  }
  onStateChange(stateId: number) {
    this.citizenListModel.cities = this.citizenListModel.cities?.filter((city) => city.stateId == stateId);
  }

  save() {
    if(this.citizenModel.firstName == undefined) {
      alert("Please enter first name.");
      return;
    }else if(this.citizenModel.lastName == undefined) {
      alert("Please enter last name.");
      return;
    }
    else if(this.citizenModel.email == undefined) {
      alert("Please enter email.");
      return;
    }
    else if(this.citizenModel.countryId == 0) {
      alert("Please select country.");
      return;
    }
    else if(this.citizenModel.stateId == 0) {
      alert("Please select state.");
      return;
    }
    else if(this.citizenModel.cityId == 0) {
      alert("Please select city.");
      return;
    }
    else if(this.citizenModel.gender == undefined) {
      alert("Please select gender.");
      return;
    }
    else if(this.citizenModel.phone == undefined) {
      alert("Please enter phone.");
      return;
    } 


    this.citizenModel.genderValue = this.citizenModel.gender === true ? 'Male' : 'Female';
    if (this.isEdit) {
      this.citizenService.update(this.citizenModel).subscribe(data => {
        alert("Updated successfully.");
        this.router.navigate(['citizen-list']);
      })
    }
    else {
      this.citizenService.insert(this.citizenModel).subscribe(data => {
        alert("Inserted successfully.");
        this.router.navigate(['citizen-list']);
      })
    }
  }

  cancel() {
    this.router.navigate(['citizen-list']);
  }
}
