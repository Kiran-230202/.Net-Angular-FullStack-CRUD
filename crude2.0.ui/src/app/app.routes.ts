import { Routes } from '@angular/router';
import { CitizenFormComponent } from './citizen-form/citizen-form.component';
import { CitizenListComponent } from './citizen-list/citizen-list.component';

export const routes: Routes = [
    {
        path:'',
        component: CitizenListComponent
    },
    {
        path:'citizen-list',
        component: CitizenListComponent
    },
    {
        path:'add',
        component: CitizenFormComponent
    },
    {
        path:'edit/:id',
        component: CitizenFormComponent
    },
    {
        path:'view/:id',
        component: CitizenFormComponent,
        data:{isView: true}
    }
];
