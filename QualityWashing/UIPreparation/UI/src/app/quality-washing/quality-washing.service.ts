import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class QualityWashingService {
  private apiUrl = 'https://localhost:5001/api';

  constructor(private http: HttpClient) {}

  
  getOrders(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Orders`);
  }
  addOrder(order: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/Orders`, order);
  }
  updateOrder(id: number, order: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/Orders/${id}`, order);
  }
  deleteOrder(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/Orders/${id}`);
  }

  
  getMachines(machineType?: string): Observable<any[]> {
    const url = machineType
      ? `${this.apiUrl}/Machines?machineType=${machineType}`
      : `${this.apiUrl}/Machines`;
    return this.http.get<any[]>(url);
  }
  addMachine(machine: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/Machines`, machine);
  }
  updateMachine(id: number, machine: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/Machines/${id}`, machine);
  }
  deleteMachine(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/Machines/${id}`);
  }

  
  getDefects(section?: string): Observable<any[]> {
    const url = section
      ? `${this.apiUrl}/Defects?section=${section}`
      : `${this.apiUrl}/Defects`;
    return this.http.get<any[]>(url);
  }
  addDefect(defect: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/Defects`, defect);
  }
  updateDefect(id: number, defect: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/Defects/${id}`, defect);
  }
  deleteDefect(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/Defects/${id}`);
  }

  
  getUsersByGroup(groupName: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/QualityControls/users-by-group/${groupName}`);
  }
  startControl(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/QualityControls/start`, data);
  }
  getControlSummary(controlId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/QualityControls/${controlId}/summary`);
  }
  addControlDefect(controlId: number, defectId: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/QualityControls/${controlId}/add-defect/${defectId}`, {});
  }
  removeControlDefect(controlId: number, defectId: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/QualityControls/${controlId}/remove-defect/${defectId}`);
  }
  finishControl(controlId: number, data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/QualityControls/${controlId}/finish`, data);
  }
}