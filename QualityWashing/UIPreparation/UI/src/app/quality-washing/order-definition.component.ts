import { Component, OnInit } from '@angular/core';
import { QualityWashingService } from './quality-washing.service';
import { LangService } from './lang.service';

@Component({
    selector: 'app-order-definition',
    template: `
    <div class="main-content">
      <div class="container-fluid">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h3>{{ lang.t('orderDefinition') }}</h3>
          <div>
            <button class="btn btn-secondary btn-sm mr-2" routerLink="/washing-home">{{ lang.t('washingHome') }}</button>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">{{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}</button>
          </div>
        </div>

        <div class="card p-3 mb-4">
          <div class="row">
            <div class="col-md-4 mb-2">
              <label>{{ lang.t('orderNumber') }}</label>
              <input class="form-control" [(ngModel)]="form.orderNumber" [disabled]="editingId !== null" />
              <small class="text-muted" *ngIf="editingId !== null">{{ lang.t('orderNumberImmutable') }}</small>
            </div>
            <div class="col-md-4 mb-2">
              <label>{{ lang.t('modelName') }}</label>
              <input class="form-control" [(ngModel)]="form.modelName" />
            </div>
            <div class="col-md-4 mb-2">
              <label>{{ lang.t('fabricType') }}</label>
              <input class="form-control" [(ngModel)]="form.fabricType" />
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
                <th>{{ lang.t('orderNumber') }}</th>
                <th>{{ lang.t('modelName') }}</th>
                <th>{{ lang.t('fabricType') }}</th>
                <th>{{ lang.t('actions') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let item of orders">
                <td>{{ item.orderNumber }}</td>
                <td>{{ item.modelName }}</td>
                <td>{{ item.fabricType }}</td>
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
export class OrderDefinitionComponent implements OnInit {
    orders: any[] = [];
    editingId: number | null = null;
    form = { orderNumber: '', modelName: '', fabricType: '' };

    constructor(private service: QualityWashingService, public lang: LangService) { }

    ngOnInit(): void {
        this.loadOrders();
    }

    loadOrders(): void {
        this.service.getOrders().subscribe(res => this.orders = res);
    }

    save(): void {
        if (!this.form.orderNumber || !this.form.modelName || !this.form.fabricType) {
            alert(this.lang.t('allFieldsRequired'));
            return;
        }

        if (this.editingId === null) {
            this.service.addOrder(this.form).subscribe(() => {
                this.resetForm();
                this.loadOrders();
            }, err => alert(err.error || 'Error'));
        } else {
            this.service.updateOrder(this.editingId, this.form).subscribe(() => {
                this.resetForm();
                this.loadOrders();
            }, err => alert(err.error || 'Error'));
        }
    }

    edit(item: any): void {
        this.editingId = item.id;
        this.form = {
            orderNumber: item.orderNumber,
            modelName: item.modelName,
            fabricType: item.fabricType
        };
    }

    remove(id: number): void {
        this.service.deleteOrder(id).subscribe(() => this.loadOrders());
    }

    resetForm(): void {
        this.editingId = null;
        this.form = { orderNumber: '', modelName: '', fabricType: '' };
    }
}