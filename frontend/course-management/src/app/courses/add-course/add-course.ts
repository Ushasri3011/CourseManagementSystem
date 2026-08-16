import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CourseService } from '../../services/course';

@Component({
  selector: 'app-add-course',
  standalone:true,
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './add-course.html',
  styleUrl: './add-course.css',
})
export class AddCourse {
  courseForm:FormGroup;
  constructor(
    private fb:FormBuilder, private courseService:CourseService
  ){
    this.courseForm=this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      duration: [0, Validators.required],
      fees: [0, Validators.required]
    })
  }
onSubmit(){
  console.log(this.courseForm.value)
  if(this.courseForm.valid){
    this.courseService.addCourse(this.courseForm.value).subscribe({
      next:(response :any) =>{alert('Course Added Successfully');
        alert('Course Added Successfully');
        console.log(response);
        this.courseForm.reset();
      }, error:(err:any)=>{console.error(err);}
    })
  }else{alert('Please fill all details');}
}

}
