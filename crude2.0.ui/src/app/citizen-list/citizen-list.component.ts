import { Component, OnInit } from '@angular/core';
import { CitizenService } from '../services/citizen.service';
import { CitizenGridModel } from '../model/citizen.model';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-citizen-list',
  imports: [CommonModule],
  templateUrl: './citizen-list.component.html',
  styleUrl: './citizen-list.component.scss'
})
export class CitizenListComponent implements OnInit {
  public citizens: CitizenGridModel = new CitizenGridModel();
  constructor(private citizenService: CitizenService, private route:Router) {
  }
  ngOnInit(){
    this.getForGrid();
  }

  public getForGrid(){
    this.citizenService.getForGrid().subscribe((data)=>{
      console.log(data)
      this.citizens = data;
    })
  }
  delete(id:number){ 
    const confirmDelete = confirm("Are you sure you want to delete this citizen?");
    if (confirmDelete) {
      this.citizenService.delete(id).subscribe(() => {
        this.citizens.citizens = this.citizens.citizens?.filter(citizen => citizen.id !== id);
        alert("Deleted successfully.");
      });
    }
  }

  edit(id:number){ 
    this.route.navigate(['edit',id])
  }

  add() {
    this.route.navigate(['add'])
  }

  view(id:number) {
  this.route.navigate(['view',id])
  }
}
