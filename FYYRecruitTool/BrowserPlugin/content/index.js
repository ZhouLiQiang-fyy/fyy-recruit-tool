//创建页面函数
function createPage () {
  const page = $('<div id="fyy_move_page"></div>')
  const h3 = $('<h3 id="fyy_move_h3">智联招聘简历提取</h3>')
  const butCheck = $('<button id="fyy_butCheck">简历校验</button>')
  const butExtract = $('<button id="fyy_butExtract">简历提取</button>')
  const labelMsg = $('<div><span id="fyy_labelMsg"></span></div>')
  page.append(h3)
  page.append(butCheck)
  page.append(butExtract)
  page.append(labelMsg)
  $('body').append(page)
  // 简历校验按钮事件
  $('#fyy_butCheck').click(async (e) => {
    //提取简历页面元素
    let pageData = ExtractElements()
    console.log(pageData)

    $.ajax({
      url: 'https://10.10.109.144/api/ZLZhaoPin/CheckCandidateInfoIsExist',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify(pageData),
      success: function(response) {
        console.log('校验', response)
        if(response.code == 0 && response.Data == true){
          // alert("当前页面简历已存在！")
          $('#fyy_labelMsg').text("当前页面简历已存在！")
        }
        else{
          // alert("当前页面简历不存在！")
          $('#fyy_labelMsg').text("当前页面简历不存在！")
        }
      },
      error: function(xhr, status, error) {
          alert("接口访问出错了！")
      }
    });
  })
  // 简历提取按钮事件
  $('#fyy_butExtract').click(async (e) => {
    //提取简历页面元素
    let pageData = ExtractElements()
    console.log(pageData)

    $.ajax({
      url: 'https://10.10.109.144/api/ZLZhaoPin/AddOrEditCandidateInfo',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify(pageData),
      success: function(response) {
        console.log('提取', response)
        if(response.code == 0 && response.Data == true){
          // alert("当前页面简历录入成功！")
          $('#fyy_labelMsg').text("当前页面简历录入成功！")
        }
        else{
          // alert("当前页面简历录入失败！")
          $('#fyy_labelMsg').text("当前页面简历录入失败！")
        }
      },
      error: function(xhr, status, error) {
          alert("接口访问出错了！")
      }
    });
  })
  //拖拽
  drag(fyy_move_page)
}

createPage()

//提取简历页面元素
function ExtractElements(){
  //姓名
  let name = document.getElementsByClassName('resume-basic__name')[0].innerHTML

  //性别
  let sex = ''
  //年龄
  let age = ''
  //出生年月
  let birth = ''
  //工作年限
  let yearsOfWorking = ''
  //学历
  let education = ''
  //现居地
  let presentAddress = ''
  //户籍地
  let censusRegister = ''
  //政治面貌
  let politicsStatus = ''
  //求职状态
  let statusOfJobSeeking = ''

  let resumeBasicChips = document.getElementsByClassName('resume-basic__chip')
  for(let i = 0; i < resumeBasicChips.length; i++){
    let elementInnerHTML = resumeBasicChips[i].innerHTML

    if(elementInnerHTML == '男' || elementInnerHTML == '女'){
      sex = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('岁') != -1 && elementInnerHTML.indexOf('年') != -1 && elementInnerHTML.indexOf('月') != -1){
      age = elementInnerHTML.split('(')[0].replace(' ','')
      birth = elementInnerHTML.split('(')[1].split(')')[0]
    }
    else if((elementInnerHTML.indexOf('年') != -1 && elementInnerHTML.length >= 2 && elementInnerHTML.length <= 5) || elementInnerHTML == '无经验'){
      yearsOfWorking = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('大专') != -1 || elementInnerHTML.indexOf('本科') != -1 || elementInnerHTML.indexOf('硕士') != -1 || elementInnerHTML.indexOf('博士') != -1){
      education = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('现居') != -1){
      presentAddress = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('户籍') != -1){
      censusRegister = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('群众') != -1 || elementInnerHTML.indexOf('团员') != -1 || elementInnerHTML.indexOf('党员') != -1){
      politicsStatus = elementInnerHTML
    }
    else if(elementInnerHTML.indexOf('在校') != -1 || elementInnerHTML.indexOf('离校') != -1 || elementInnerHTML.indexOf('在职') != -1 || elementInnerHTML.indexOf('离职') != -1){
      statusOfJobSeeking = elementInnerHTML
    }
  }

  //求职期望
  let workExpectations = []
  //教育经历
  let educationExperiences = []
  //工作经历
  let workExperiences = []

  let resumeContentSections = document.getElementsByClassName('resume-content__section')
  for(let i = 0; i < resumeContentSections.length; i++){
    let resumeContentSection = resumeContentSections[i]
    let resumeContentTitle = resumeContentSection.getElementsByClassName('resume-content__title')[0].innerHTML

    if(resumeContentTitle.indexOf('求职期望') != -1){
      let resumeContentBodys = resumeContentSection.getElementsByClassName('resume-content__body')[0].getElementsByClassName('is-mb-12')

      for(let a = 0; a < resumeContentBodys.length; a++){
        let resumeContentBody = resumeContentBodys[a]
        let resumeContentMainArr = resumeContentBody.getElementsByClassName('resume-content__main')[0].innerText.replace('\r', '').replace('\n', '').split(' ')
        let resumeContentChipArr = resumeContentBody.getElementsByClassName('is-mt-4')[0].innerText.replace('\r', '').replace('\n', '').split(' ')

        //期望岗位
        let desiredPosition = resumeContentMainArr[0]
        //期望薪资
        let salaryExpectation = resumeContentMainArr[1]
        //期望工作地点
        let desiredJobLocation = resumeContentChipArr[0]
        //期望行业
        let desiredIndustry = resumeContentChipArr.length >= 3 ? resumeContentChipArr.slice(1, resumeContentChipArr.length - 1).join('') : ''
        //期望工作性质
        let expectedNatureOfWork = resumeContentChipArr.length >= 3 ? resumeContentChipArr[resumeContentChipArr.length - 1] : (resumeContentChipArr.length == 2 ? resumeContentChipArr[1] : '')

        let workExpectation = {
          DesiredPosition: desiredPosition,
          SalaryExpectation: salaryExpectation,
          DesiredJobLocation: desiredJobLocation,
          DesiredIndustry: desiredIndustry,
          ExpectedNatureOfWork: expectedNatureOfWork
        }

        workExpectations.push(workExpectation)
      }
    }
    else if(resumeContentTitle.indexOf('教育经历') != -1){
      let kmTimelineItems = resumeContentSection.getElementsByClassName('km-timeline__item')
      
      for(let a = 0; a < kmTimelineItems.length; a++){
        let kmTimelineItem = kmTimelineItems[a]
        let resumeContentMainArr = kmTimelineItem.getElementsByClassName('resume-content__main')[0].innerText.replace('\r', '').replace('\n', '').split(' ')

        //毕业学校
        let schoolOfGraduation = resumeContentMainArr[0]
        //专业
        let specialty = resumeContentMainArr[1]

        let resumeContentChips = kmTimelineItem.getElementsByClassName('resume-content__chip')
        //就读时间
        let studyingTime = resumeContentChips[0].innerText
        //学历
        let education = resumeContentChips[1].innerText.replace(' ', '')
        //学制
        let educationSystem = resumeContentChips[2].innerText

        let educationExperience = {
          SchoolOfGraduation: schoolOfGraduation,
          Specialty: specialty,
          StudyingTime: studyingTime,
          Education: education,
          EducationSystem: educationSystem
        }

        educationExperiences.push(educationExperience)
      }
    }
    else if(resumeContentTitle.indexOf('工作经历') != -1){
      let kmTimelineItems = resumeContentSection.getElementsByClassName('km-timeline__item')

      for(let a = 0; a < kmTimelineItems.length; a++){
        let kmTimelineItem = kmTimelineItems[a]
        let resumeContentMainArr = kmTimelineItem.getElementsByClassName('resume-content__main')[0].innerText.replace('\r', '').replace('\n', '').split(' ')
        let resumeContentChipArr = kmTimelineItem.getElementsByClassName('is-mt-4')[0].innerText.replace('\r', '').replace('\n', '').split(' ')

        console.log('resumeContentChipArr', resumeContentChipArr)

        //公司
        let company = resumeContentMainArr[0]
        //岗位
        let position = resumeContentMainArr.slice(1).join(' ')
        //行业
        let industry = resumeContentChipArr[0]
        //薪资
        let salary = resumeContentChipArr[1].indexOf('K') != -1 ? resumeContentChipArr[1] : ''
        //工作年限
        let workYear = resumeContentChipArr[1].indexOf('K') != -1 ? resumeContentChipArr.slice(2).join('') : resumeContentChipArr.slice(1).join('')
        //工作描述
        let jobDescription = kmTimelineItem.getElementsByClassName('is-mt-12')[0].innerText.replace('\r', '').replace('\n', '')

        let workExperience = {
          Company: company,
          Position: position,
          Industry: industry,
          Salary: salary,
          WorkYear: workYear,
          JobDescription: jobDescription
        }

        workExperiences.push(workExperience)
      }
    }
  }
  
  //页面数据
  let data = {
    Name: name,
    Sex: sex,
    Age: age,
    Birth: birth,
    YearsOfWorking: yearsOfWorking,
    Education: education,
    PresentAddress: presentAddress,
    CensusRegister: censusRegister,
    PoliticsStatus: politicsStatus,
    StatusOfJobSeeking: statusOfJobSeeking,
    WorkExpectations: workExpectations,
    EducationExperiences: educationExperiences,
    WorkExperiences: workExperiences
  }

  return data
}

//拖拽
function drag(ele) {
  let oldX, oldY, newX, newY
  ele.onmousedown = function (e) {
    if (!fyy_move_page.style.right && !fyy_move_page.style.bottom) {
      fyy_move_page.style.right = 0
      fyy_move_page.style.bottom = 0
    }
    oldX = e.clientX
    oldY = e.clientY
    document.onmousemove = function (e) {
      newX = e.clientX
      newY = e.clientY
      fyy_move_page.style.right = parseInt(fyy_move_page.style.right) - newX + oldX + 'px'
      fyy_move_page.style.bottom = parseInt(fyy_move_page.style.bottom) - newY + oldY + 'px'
      oldX = newX
      oldY = newY
    }
    document.onmouseup = function () {
      document.onmousemove = null
      document.onmouseup = null
    }
  }
}