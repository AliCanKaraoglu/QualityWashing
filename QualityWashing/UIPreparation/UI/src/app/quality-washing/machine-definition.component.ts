import { Component, OnInit } from '@angular/core';
import { QualityWashingService } from './quality-washing.service';
import { LangService } from './lang.service';

@Component({
    selector: 'app-machine-definition',
    template: `
    <div class="main-content">
      <div class="container-fluid">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h3>{{ lang.t('machineDefinition') }}</h3>
          <div>
            <button class="btn btn-secondary btn-sm mr-2" routerLink="/washing-home">{{ lang.t('washingHome') }}</button>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">{{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}</button>
          </div>
        </div>

        <div class="card p-3 mb-4">
          <div class="row">
            <div class="col-md-6 mb-2">
              <label>{{ lang.t('machineName') }}</label>
              <input class="form-control" [(ngModel)]="form.machineName" />
            </div>
            <div class="col-md-6 mb-2">
              <label>{{ lang.t('machineType') }}</label>
              <select class="form-control" [(ngModel)]="form.machineType">
                <option value="Washing">{{ lang.t('Washing') }}</option>
                <option value="Drying">{{ lang.t('Drying') }}</option>
                <option value="Squeezing">{{ lang.t('Squeezing') }}</option>
              </select>
            </div>
          </div>
          <div class="mt-3">
            <button class="btn btn-success btn-sm mr-2" (click)="save()">
              {{ editingId === null ? lang.t('add') : lang.t('update') }}
            </button>
            <button class="btn btn-light btn-sm" *ngIf="editingId !== null" (click)="resetForm()">
              {{ lang.t('cancel') }}
            </button>
          </div>
        </div>

        <div class="card p-3">
          <table class="table table-bordered table-sm">
            <thead>
              <tr>
                <th>{{ lang.t('machineName') }}</th>
                <th>{{ lang.t('machineType') }}</th>
                <th>{{ lang.t('actions') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let item of machines">
                <td>{{ item.machineName }}</td>
                <td>{{ lang.t(item.machineType) }}</td>
                <td>
                  <button class="btn btn-warning btn-sm mr-1" (click)="edit(item)">{{ lang.t('edit') }}</button>
                  <button class="btn btn-danger btn-sm" (click)="remove(item.id)">{{ lang.t('delete') }}</button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  `
})
export class MachineDefinitionComponent implements OnInit {
    machines: any[] = [];
    editingId: number | null = null;
    form = { machineName: '', machineType: 'Washing' };

    constructor(private service: QualityWashingService, public lang: LangService) { }

    ngOnInit(): void {
        this.loadMachines();
    }

    loadMachines(): void {
        this.service.getMachines().subscribe(res => this.machines = res);
    }

    save(): void {
        if (!this.form.machineName || !this.form.machineType) {
            alert(this.lang.t('allFieldsRequired'));
            return;
        }

        if (this.editingId === null) {
            this.service.addMachine(this.form).subscribe(() => {
                this.resetForm();
                this.loadMachines();
            });
        } else {
            this.service.updateMachine(this.editingId, this.form).subscribe(() => {
                this.resetForm();
                this.loadMachines();
            });
        }
    }

    edit(item: any): void {
        this.editingId = item.id;
        this.form = { machineName: item.machineName, machineType: item.machineType };
    }

    remove(id: number): void {
        this.service.deleteMachine(id).subscribe(() => this.loadMachines());
    }

    resetForm(): void {
        this.editingId = null;
        this.form = { machineName: '', machineType: 'Washing' };
    }
}