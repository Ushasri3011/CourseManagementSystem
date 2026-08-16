import { Routes } from '@angular/router';
import { CourseList } from './courses/course-list/course-list';
import { AddCourse } from './courses/add-course/add-course';
import { EditCourse } from './courses/edit-course/edit-course';

export const routes: Routes = [{
    path:'',
    component:CourseList
},
{
    path:'add-course',
    component:AddCourse
},
{
    path:'edit-course/:id',
    component:EditCourse
}
];
