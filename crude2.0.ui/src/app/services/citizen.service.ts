import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CitizenGridModel, CitizenListModel, CitizenModel } from '../model/citizen.model';
import { map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CitizenService {

  constructor(private http: HttpClient) { }

  public insert(citizen: CitizenModel): Observable<number>{
    return this.http.post<number>("https://localhost:7119/api/Citizen/insert-citizen",citizen).pipe(
      map((res:number)=>{
        return res;
      })
    )
  }

  public update(citizen: CitizenModel): Observable<number>{
    return this.http.post<number>("https://localhost:7119/api/Citizen/update-citizen",citizen).pipe(
      map((res:number)=>{
        return res;
      })
    )
  }

  public delete(id:number){
    return this.http.post(`https://localhost:7119/api/Citizen/delete-citizen/${id}`,null).pipe(
      map((res:any)=>{
        return res;
      })
    )
  }

  public getForGrid(): Observable<CitizenGridModel>{
    return this.http.get<CitizenGridModel>("https://localhost:7119/api/Citizen/select-for-grid").pipe(
      map((res:CitizenGridModel)=>{
        return res;
      })
    )
  }

  public getById(id:number): Observable<CitizenModel>{
    return this.http.post<CitizenModel>(`https://localhost:7119/api/Citizen/select-citizen-by-id/${id}`,null).pipe(
      map((res:CitizenModel)=>{
        return res;
      })
    )
  }

  public getForList(): Observable<CitizenListModel>{
    return this.http.get<CitizenListModel>("https://localhost:7119/api/Citizen/select-for-list").pipe(
      map((res:CitizenListModel)=>{
        return res;
      })
    )
  }
}
