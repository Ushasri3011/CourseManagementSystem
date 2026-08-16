import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CourseService } from '../../services/course';
import { FormBuilder, FormGroup,ReactiveFormsModule,Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import {Router} from '@angular/router';


@Component({
  selector: 'app-edit-course',
  imports: [CommonModule,ReactiveFormsModule,],
  templateUrl: './edit-course.html',
  styleUrl: './edit-course.css',
})
export class EditCourse implements OnInit{
  CourseId!:Number;
  editcourseForm!:FormGroup;
  constructor(
    private fb:FormBuilder,
    private route:ActivatedRoute,
    private courseService:CourseService,
    private router:Router
  ){
    this.editcourseForm=this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      duration: [0, Validators.required],
      fees: [0, Validators.required]
    })
  }

  ngOnInit(){
    console.log('Entered edit-course');
     this.CourseId = Number(this.route.snapshot.paramMap.get('id'));
 console.log('courseid '+ this.CourseId);
     this.courseService.getCoursebyId(this.CourseId).subscribe({next: (course)=>{
      this.editcourseForm.patchValue(course);
     }, error:(err)=> console.error('Error loading course',err)
    });
  }

  onSubmit(){
    console.log(this.editcourseForm.value)
  if(this.editcourseForm.valid){
    this.courseService.editcourse(this.CourseId ,this.editcourseForm.value).subscribe({
      next:(response :any) =>{alert('Course Updated Successfully');
        alert('Course Updated Successfully');
        console.log(response);
        this.router.navigate(['/']);
        //this.editcourseForm.reset();
      }, error:(err:any)=>{console.error(err);
        alert('Something went wrong while updating the course');
      }
    })
  }else{alert('Please fill all details');}
  }
}
