import { Component, OnInit } from '@angular/core';
import { QualityWashingService } from './quality-washing.service';
import { LangService } from './lang.service';

@Component({
    selector: 'app-defect-definition',
    template: `
    <div class="main-content">
      <div class="container-fluid">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h3>{{ lang.t('defectDefinition') }}</h3>
          <div>
            <button class="btn btn-secondary btn-sm mr-2" routerLink="/washing-home">{{ lang.t('washingHome') }}</button>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">{{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}</button>
          </div>
        </div>

        <div class="card p-3 mb-4">
          <div class="row">
            <div class="col-md-3 mb-2">
              <label>{{ lang.t('defectName') }}</label>
              <input class="form-control" [(ngModel)]="form.defectName" />
            </div>
            <div class="col-md-2 mb-2">
              <label>{{ lang.t('section') }}</label>
              <select class="form-control" [(ngModel)]="form.section">
                <option value="Zemin">Zemin</option>
                <option value="Random">Random</option>
                <option value="E-flow">E-flow</option>
                <option value="Notr">Nötr</option>
              </select>
            </div>
            <div class="col-md-2 mb-2">
              <label>{{ lang.t('sortOrder') }}</label>
              <input type="number" class="form-control" [(ngModel)]="form.sortOrder" />
            </div>
            <div class="col-md-2 mb-2">
              <label>{{ lang.t('colorCode') }}</label>
              <input type="color" class="form-control" [(ngModel)]="form.colorCode" style="height: 38px;" />
            </div>
            <div class="col-md-3 mb-2 d-flex align-items-center pt-4">
              <input type="checkbox" id="isDefectChk" [(ngModel)]="form.isDefect" class="mr-2" />
              <label for="isDefectChk" class="mb-0">{{ lang.t('isDefect') }}</label>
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
                <th>{{ lang.t('sortOrder') }}</th>
                <th>{{ lang.t('defectName') }}</th>
                <th>{{ lang.t('section') }}</th>
                <th>{{ lang.t('isDefect') }}</th>
                <th>{{ lang.t('colorCode') }}</th>
                <th>{{ lang.t('actions') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let item of defects">
                <td>{{ item.sortOrder }}</td>
                <td>{{ item.defectName }}</td>
                <td>{{ item.section }}</td>
                <td>{{ item.isDefect ? lang.t('yes') : lang.t('no') }}</td>
                <td>
                  <span style="display:inline-block; width:24px; height:16px; border:1px solid #000; vertical-align:middle;"
                        [ngStyle]="{'background-color': item.colorCode}"></span>
                  {{ item.colorCode }}
                </td>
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
export class DefectDefinitionComponent implements OnInit {
    defects: any[] = [];
    editingId: number | null = null;
    form = { defectName: '', isDefect: true, sortOrder: 1, section: 'Zemin', colorCode: '#dc3545' };

    constructor(private service: QualityWashingService, public lang: LangService) { }

    ngOnInit(): void {
        this.loadDefects();
    }

    loadDefects(): void {
        this.service.getDefects().subscribe(res => this.defects = res);
    }

    save(): void {
        if (!this.form.defectName) {
            alert(this.lang.t('allFieldsRequired'));
            return;
        }

        if (this.editingId === null) {
            this.service.addDefect(this.form).subscribe(() => {
                this.resetForm();
                this.loadDefects();
            });
        } else {
            this.service.updateDefect(this.editingId, this.form).subscribe(() => {
                this.resetForm();
                this.loadDefects();
            });
        }
    }

    edit(item: any): void {
        this.editingId = item.id;
        this.form = {
            defectName: item.defectName,
            isDefect: item.isDefect,
            sortOrder: item.sortOrder,
            section: item.section,
            colorCode: item.colorCode
        };
    }

    remove(id: number): void {
        this.service.deleteDefect(id).subscribe(() => this.loadDefects());
    }

    resetForm(): void {
        this.editingId = null;
        this.form = { defectName: '', isDefect: true, sortOrder: 1, section: 'Zemin', colorCode: '#dc3545' };
    }
}